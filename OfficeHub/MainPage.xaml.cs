using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.ApplicationModel;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Foundation.Metadata;
using Windows.Storage;
using Windows.Storage.AccessCache;
using Windows.Storage.Pickers;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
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
            "首页", "创建", "聊天", "设置",
            "Word", "Excel", "PowerPoint", 
            "下载 Office（Microsoft）", "下载 Office Tool Plus", "购买 Office", 
            "新建 Microsoft Word 文档", "新建 Microsoft Excel 工作表", "新建 Microsoft PowerPoint 演示文稿"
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

        private async void CreateDocx()
        {
            var picker = new FileSavePicker();
            picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
            picker.FileTypeChoices.Add("Microsoft Word 文档", new List<string> { ".docx" });
            picker.SuggestedFileName = "新建 Microsoft Word 文档";

            StorageFile file = await picker.PickSaveFileAsync();
        }

        private async void CreateXlsx()
        {
            var picker = new FileSavePicker();
            picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
            picker.FileTypeChoices.Add("Microsoft Excel 工作表", new List<string> { ".xlsx" });
            picker.SuggestedFileName = "新建 Microsoft Excel 工作表";

            StorageFile file = await picker.PickSaveFileAsync();
        }

        private async void CreatePptx()
        {
            var picker = new FileSavePicker();
            picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
            picker.FileTypeChoices.Add("Microsoft PowerPoint 演示文稿", new List<string> { ".pptx" });
            picker.SuggestedFileName = "新建 Microsoft PowerPoint 演示文稿";

            StorageFile file = await picker.PickSaveFileAsync();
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

        private void SearchBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
        {
            string picked = args.SelectedItem.ToString();

            Executefor(picked);
        }

        private void SearchBox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
        {
            string chosen;

            if (args.ChosenSuggestion != null)
            {
                chosen = args.ChosenSuggestion.ToString();
            }
            else
            {
                var items = sender.ItemsSource as string[];
                if (items == null || items.Length == 0) return;
                chosen = items[0];
            }

            Executefor(chosen);
        }

        private async void Executefor(string picked)
        {
            switch (picked)
            {
                case "Word":
                    RunWinWord();
                    break;
                case "Excel":
                    RunExcel();
                    break;
                case "PowerPoint":
                    RunPPT();
                    break;
                case "首页":
                    ContentFrame.Navigate(typeof(HomePage));
                    break;
                case "创建":
                    ContentFrame.Navigate(typeof(CreatePage));
                    break;
                case "聊天":
                    ContentFrame.Navigate(typeof(ChatPage));
                    break;
                case "设置":
                    ContentFrame.Navigate(typeof(SettingsPage));
                    break;
                case "下载 Office（Microsoft）":
                    await Launcher.LaunchUriAsync(new Uri("https://www.microsoft.com/zh-cn/download/office"));
                    break;
                case "下载 Office Tool Plus":
                    await Launcher.LaunchUriAsync(new Uri("https://www.officetool.plus/zh-cn/"));
                    break;
                case "购买 Office":
                    await Launcher.LaunchUriAsync(new Uri("https://www.microsoft.com/zh-cn/microsoft-365/buy/compare-all-microsoft-365-products?icid=mscom_marcom_M365#FamilyAnnualPaidYearly"));
                    break;
                case "新建 Microsoft Word 文档":
                    CreateDocx();
                    break;
                case "新建 Microsoft Excel 工作表":
                    CreateXlsx();
                    break;
                case "新建 Microsoft PowerPoint 演示文稿":
                    CreatePptx();
                    break;
            }
        }
    }
}
