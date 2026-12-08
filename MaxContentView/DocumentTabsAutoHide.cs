using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.VisualStudio.PlatformUI;
using Microsoft.VisualStudio.PlatformUI.Shell;
using Microsoft.VisualStudio.PlatformUI.Shell.Controls;

namespace MaxContentView
{
	internal sealed class DocumentTabsAutoHide : IDisposable
	{
		private readonly Window _window;
		private readonly OptionPage _options;
		private readonly DispatcherTimer _timer;
		private readonly Dictionary<DocumentGroupContainerControl, TabStrip> _strips = new Dictionary<DocumentGroupContainerControl, TabStrip>();
		private readonly HashSet<DocumentGroupContainerControl> _unsupportedGroups = new HashSet<DocumentGroupContainerControl>();
		private bool _layoutChanged = true;
		private Dock _placement;

		public DocumentTabsAutoHide(Window window, OptionPage options)
		{
			_window = window;
			_options = options;
			_timer = new DispatcherTimer(DispatcherPriority.Background, window.Dispatcher) { Interval = TimeSpan.FromMilliseconds(50) };
			_timer.Tick += Tick;
			_window.LayoutUpdated += LayoutUpdated;
			UpdateOptions();
		}

		public void UpdateOptions()
		{
			RestoreStrips();
			_layoutChanged = true;
			_timer.IsEnabled = _options.VerticalTabsAutoHide;
		}

		private void LayoutUpdated(object sender, EventArgs e)
		{
			_layoutChanged = true;
		}

		private void Tick(object sender, EventArgs e)
		{
			var placement = ViewManager.Instance.Preferences.DocumentTabPanelDockLocation;
			if (_layoutChanged || placement != _placement) {
				_layoutChanged = false;
				_placement = placement;
				var groups = _window.FindDescendants<DocumentGroupContainerControl>().ToList();
				foreach (var pair in _strips.ToList()) {
					if (!groups.Contains(pair.Key) || !pair.Value.MatchesLayout(placement)) {
						pair.Value.Restore();
						_strips.Remove(pair.Key);
					}
				}
				_unsupportedGroups.RemoveWhere(group => !groups.Contains(group));
				foreach (var group in groups) {
					if (_strips.ContainsKey(group) || (placement != Dock.Left && placement != Dock.Right)) {
						continue;
					}
					var strip = TabStrip.Create(group, placement);
					if (strip != null) {
						_unsupportedGroups.Remove(group);
						_strips.Add(group, strip);
					} else if (_unsupportedGroups.Add(group)) {
						Trace.TraceWarning("MaxContentView: cannot locate the native vertical document tab layout; leaving this group unchanged.");
					}
				}
			}

			Point? position = null;
			if (_window.IsActive) {
				NativePoint cursor;
				if (GetCursorPos(out cursor)) {
					position = new Point(cursor.X, cursor.Y);
				} else {
					Trace.TraceError("MaxContentView: GetCursorPos failed: {0}", Marshal.GetLastWin32Error());
				}
			}
			foreach (var strip in _strips.Values) {
				strip.Update(position, _options.TabsMouseEnterDelay, _options.TabsMouseLeaveDelay);
			}
		}

		private void RestoreStrips()
		{
			foreach (var strip in _strips.Values) {
				strip.Restore();
			}
			_strips.Clear();
			_unsupportedGroups.Clear();
		}

		public void Dispose()
		{
			_timer.Stop();
			_timer.Tick -= Tick;
			_window.LayoutUpdated -= LayoutUpdated;
			RestoreStrips();
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct NativePoint
		{
			public int X;
			public int Y;
		}

		[DllImport("user32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool GetCursorPos(out NativePoint point);

		private sealed class TabStrip
		{
			private const double EdgeSize = 12;
			private const double CollapsedWidth = 2;
			private readonly DocumentGroupContainerControl _group;
			private readonly ControlTemplate _template;
			private readonly Dock _placement;
			private readonly FrameworkElement _host;
			private readonly FrameworkElement _splitter;
			private readonly ColumnDefinition _column;
			private readonly List<PropertyValue> _savedValues = new List<PropertyValue>();
			private readonly Stopwatch _transition = new Stopwatch();
			private bool _visible = true;

			private TabStrip(DocumentGroupContainerControl group, Dock placement, FrameworkElement host, FrameworkElement splitter, ColumnDefinition column)
			{
				_group = group;
				_template = group.Template;
				_placement = placement;
				_host = host;
				_splitter = splitter;
				_column = column;
				SetVisible(false);
			}

			public static TabStrip Create(DocumentGroupContainerControl group, Dock placement)
			{
				var host = group.Template?.FindName("PART_TabListHost", group) as FrameworkElement;
				var splitter = group.Template?.FindName("PART_Splitter", group) as GridSplitter;
				var content = group.Template?.FindName("DocumentGroups", group) as FrameworkElement;
				var grid = host?.GetVisualOrLogicalParent() as Grid;
				if (host == null || splitter == null || content == null || grid == null
					|| content.GetVisualOrLogicalParent() != grid || splitter.GetVisualOrLogicalParent() != grid) {
					return null;
				}
				int column = Grid.GetColumn(host);
				int contentColumn = Grid.GetColumn(content);
				if (Grid.GetColumnSpan(host) != 1 || column >= grid.ColumnDefinitions.Count
					|| (column >= contentColumn && column < contentColumn + Grid.GetColumnSpan(content))) {
					return null;
				}
				return new TabStrip(group, placement, host, splitter, grid.ColumnDefinitions[column]);
			}

			public bool MatchesLayout(Dock placement)
			{
				return _group.IsLoaded && _group.Template == _template && placement == _placement;
			}

			public void Update(Point? screenPosition, int enterDelay, int leaveDelay)
			{
				bool overEdge = false;
				if (screenPosition.HasValue && _group.IsVisible && _group.ActualWidth > 0 && _group.ActualHeight > 0) {
					var point = _group.PointFromScreen(screenPosition.Value);
					double x = _placement == Dock.Left ? point.X : _group.ActualWidth - point.X;
					overEdge = x >= 0 && x <= EdgeSize && point.Y >= 0 && point.Y <= _group.ActualHeight;
				}
				bool keepVisible = screenPosition.HasValue && (_host.IsMouseOver || _host.IsKeyboardFocusWithin
					|| _splitter.IsMouseOver || _splitter.IsKeyboardFocusWithin || _splitter.IsMouseCaptureWithin
					|| IsInsideHost(Mouse.Captured as DependencyObject)
					|| _host.FindDescendants<FrameworkElement>().Concat(new[] { _host }).Any(element =>
						element.ContextMenu?.IsOpen == true || (element is Popup popup && popup.IsOpen)));
				bool shouldChange = _visible ? !overEdge && !keepVisible : overEdge;
				if (!shouldChange) {
					_transition.Reset();
					return;
				}
				if (!_transition.IsRunning) {
					_transition.Start();
				}
				if (_transition.ElapsedMilliseconds >= (_visible ? leaveDelay : enterDelay)) {
					SetVisible(!_visible);
					_transition.Reset();
				}
			}

			private bool IsInsideHost(DependencyObject element)
			{
				while (element != null) {
					if (element == _host) {
						return true;
					}
					element = element.GetVisualOrLogicalParent();
				}
				return false;
			}

			private void SetVisible(bool visible)
			{
				if (_visible == visible) {
					return;
				}
				_visible = visible;
				if (visible) {
					foreach (var value in _savedValues) {
						value.Restore();
					}
					_savedValues.Clear();
				} else {
					SetProperty(_host, FrameworkElement.MinWidthProperty, 0.0);
					SetProperty(_host, FrameworkElement.WidthProperty, CollapsedWidth);
					SetProperty(_host, UIElement.VisibilityProperty, Visibility.Hidden);
					SetProperty(_column, ColumnDefinition.MinWidthProperty, 0.0);
					SetProperty(_column, ColumnDefinition.WidthProperty, new GridLength(CollapsedWidth));
					SetProperty(_splitter, UIElement.VisibilityProperty, Visibility.Collapsed);
				}
			}

			private void SetProperty(DependencyObject element, DependencyProperty property, object value)
			{
				_savedValues.Add(new PropertyValue(element, property));
				element.SetCurrentValue(property, value);
			}

			public void Restore()
			{
				SetVisible(true);
				_transition.Reset();
			}

			private sealed class PropertyValue
			{
				private readonly DependencyObject _element;
				private readonly DependencyProperty _property;
				private readonly object _localValue;
				private readonly object _value;

				public PropertyValue(DependencyObject element, DependencyProperty property)
				{
					_element = element;
					_property = property;
					_localValue = element.ReadLocalValue(property);
					_value = element.GetValue(property);
				}

				public void Restore()
				{
					// Clearing an originally unset value lets placement/theme triggers take effect again.
					if (_localValue == DependencyProperty.UnsetValue) {
						_element.ClearValue(_property);
					} else {
						_element.SetCurrentValue(_property, _value);
					}
				}
			}
		}
	}
}
