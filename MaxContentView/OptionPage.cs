using Microsoft.VisualStudio.Shell;
using System;
using System.ComponentModel;

namespace MaxContentView
{
	public class OptionPage: DialogPage, INotifyPropertyChanged
	{
		bool _hideTabs = false;
		[DisplayName("Hide tabs")]
		[Description("Whether to hide tab bar")]
		public bool HideTabs
		{
			get
			{
				return _hideTabs;
			}
			set
			{
				if(_hideTabs == value)
				{
					return;
				}

				_hideTabs = value;
				PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(HideTabs)));
			}
		}

		bool _verticalTabsAutoHide = false;
		[DisplayName("Auto-hide vertical document tabs")]
		[Description("Hide left/right document tabs; hover the corresponding side edge of the document container to reveal them. Takes precedence over Hide tabs.")]
		public bool VerticalTabsAutoHide
		{
			get { return _verticalTabsAutoHide; }
			set
			{
				if(_verticalTabsAutoHide == value)
				{
					return;
				}
				_verticalTabsAutoHide = value;
				PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(VerticalTabsAutoHide)));
			}
		}

		int _tabsMouseEnterDelay = 300;
		[DisplayName("Tabs mouse enter delay")]
		[Description("Milliseconds to hover the left/right document-container edge before vertical tabs appear.")]
		public int TabsMouseEnterDelay
		{
			get { return _tabsMouseEnterDelay; }
			set
			{
				value = Math.Max(value,0);
				if(_tabsMouseEnterDelay == value)
				{
					return;
				}
				_tabsMouseEnterDelay = value;
				PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(TabsMouseEnterDelay)));
			}
		}

		int _tabsMouseLeaveDelay = 500;
		[DisplayName("Tabs mouse leave delay")]
		[Description("Milliseconds after leaving the vertical tabs before they hide again.")]
		public int TabsMouseLeaveDelay
		{
			get { return _tabsMouseLeaveDelay; }
			set
			{
				value = Math.Max(value,0);
				if(_tabsMouseLeaveDelay == value)
				{
					return;
				}
				_tabsMouseLeaveDelay = value;
				PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(TabsMouseLeaveDelay)));
			}
		}

		bool _titleBarAutoHide = true;
		[DisplayName("Hide title and menu bars")]
		[Description("You can access menu bar using hotkey: Alt")]
		public bool TitleBarAutoHide
		{
			get
			{
				return _titleBarAutoHide;
			}
			set
			{
				if(_titleBarAutoHide == value)
				{
					return;
				}

				_titleBarAutoHide = value;
				PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(TitleBarAutoHide)));
			}
		}

		bool _hideMenuOnly = false;
		[DisplayName("Hide menu only")]
		[Description("Hide menu bar but leave title bar visible")]
		public bool HideMenuOnly
		{
			get
			{
				return _hideMenuOnly;
			}
			set
			{
				if(_hideMenuOnly == value)
				{
					return;
				}

				_hideMenuOnly = value;
				PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(HideMenuOnly)));
			}
		}

		bool _hideFeedback = true;
		[DisplayName("Hide feedback button")]
		[Description("Hide Feedback button panel")]
		public bool HideFeedback
		{
			get
			{
				return _hideFeedback;
			}
			set
			{
				if(_hideFeedback == value)
				{
					return;
				}

				_hideFeedback = value;
				PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(HideFeedback)));
			}
		}

		int _collapsedTitleHeight = 2;
		[DisplayName("Collapsed title height")]
		[Description("Height of collapsed title bar. If set to zero removes it completely but menu cannot expand on mouse over.")]
		public int CollapsedTitleHeight
		{
			get
			{
				return _collapsedTitleHeight;
			}
			set
			{
				if(_collapsedTitleHeight == value)
				{
					return;
				}

				_collapsedTitleHeight = Math.Max(value,0);
				PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(CollapsedTitleHeight)));
			}
		}

		int _mouseEnterDelay = 0;
		[DisplayName("Menu mouse enter delay")]
		[Description("Delay after mouse enters collapsed menu and before menu pops up")]
		public int MouseEnterDelay
		{
			get
			{
				return _mouseEnterDelay;
			}
			set
			{
				if(_mouseEnterDelay == value)
				{
					return;
				}

				_mouseEnterDelay = Math.Max(value,0);
				PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(MouseEnterDelay)));
			}
		}

		int _mouseLeaveDelay = 0;
		[DisplayName("Menu mouse leave delay")]
		[Description("Delay after mouse leaves menu and before menu collapses back")]
		public int MouseLeaveDelay
		{
			get
			{
				return _mouseLeaveDelay;
			}
			set
			{
				if(_mouseLeaveDelay == value)
				{
					return;
				}

				_mouseLeaveDelay = Math.Max(value,0);
				PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(MouseLeaveDelay)));
			}
		}
		public event PropertyChangedEventHandler PropertyChanged;
	}
}
