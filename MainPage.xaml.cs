using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.ApplicationModel;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Foundation.Metadata;
using Windows.Storage;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x804 上介绍了“空白页”项模板

namespace OfficeHub
{
    /// <summary>
    /// 可用于自身或导航至 Frame 内部的空白页。
    /// </summary>
    public sealed partial class MainPage : Page
    {
        private string[] SearchItems = new string[]
        {
            "Word", "Excel", "PowerPoint"
        };

        public MainPage()
        {
            this.InitializeComponent();
        }

        private void OfficeNav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.IsSettingsSelected)
            {
                ContentFrame.Navigate(typeof(SettingsPage));
            }

            var selectedItem = args.SelectedItem as NavigationViewItem;
            if (selectedItem == null) return;

            string tag = selectedItem.Tag?.ToString();
            switch (tag)
            {
                case "HomePage":
                    ContentFrame.Navigate(typeof(HomePage));
                    break;
                case "CreatePage":
                    ContentFrame.Navigate(typeof(CreatePage));
                    break;
                case "ChatPage":
                    ContentFrame.Navigate(typeof(ChatPage));
                    break;
                case "Word":
                    RunWinWord();
                    break;
                case "Excel":
                    RunExcel();
                    break;
                case "PPT":
                    RunPPT();
                    break;
            }
        }

        private void ContentFrame_Navigated(object sender, NavigationEventArgs e)
        {
            OfficeNav.IsBackEnabled = ContentFrame.CanGoBack;
            
            string pageName = e.SourcePageType.Name;
            foreach (var obj in OfficeNav.MenuItems)
            {
                if (obj is NavigationViewItem item && item.Tag?.ToString() == pageName)
                {
                    OfficeNav.SelectedItem = item;
                    break;
                }
            }
        }

        private void OfficeNav_Loaded(object sender, RoutedEventArgs e)
        {
            OfficeNav.SelectedItem = OfficeNav.MenuItems[0];
        }

        private void OfficeNav_BackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args)
        {
            if (ContentFrame.CanGoBack)
            {
                ContentFrame.GoBack();
            }
        }

        private async void RunWinWord()
        {
            await FullTrustProcessLauncher.LaunchFullTrustProcessForCurrentAppAsync("Word");
        }

        private async void RunExcel()
        {
            await FullTrustProcessLauncher.LaunchFullTrustProcessForCurrentAppAsync("Excel");
        }

        private async void RunPPT()
        {
            await FullTrustProcessLauncher.LaunchFullTrustProcessForCurrentAppAsync("PowerPoint");
        }

        private void SearchBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
        {
            var searchbox = (AutoSuggestBox)sender;
            var filtered = SearchItems.Where(p => p.Contains(searchbox.Text, StringComparison.OrdinalIgnoreCase)).ToArray();

            if (filtered.Length == 0)
            {
                searchbox.ItemsSource = new string[] { "未找到搜索" };
            }
            else
            {
                searchbox.ItemsSource = filtered;
            }
        }
    }
}
