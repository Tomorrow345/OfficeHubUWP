using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using OfficeHub.Models;

// https://go.microsoft.com/fwlink/?LinkId=234238 上介绍了“空白页”项模板

namespace OfficeHub
{
    /// <summary>
    /// 可用于自身或导航至 Frame 内部的空白页。
    /// </summary>
    public sealed partial class CreatePage : Page
    {
        private List<OfficeFile> OfficeFiles;
    
        public CreatePage()
        {
            this.InitializeComponent();
            OfficeFiles = OfficeFileManager.GetOfficeFiles();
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

        private void CreateOfficeFilesGridView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var ofcfile = (OfficeFile)e.ClickedItem;
            var fileID = ofcfile.FileID;
            switch (fileID)
            {
                case "1":
                    CreateDocx();
                    break;
                case "2":
                    CreateXlsx();
                    break;
                case "3":
                    CreatePptx();
                    break;
            }
        }
    }
}
