using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfficeHub.Models
{
    public class OfficeFile
    {
        public string FileID { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
    }

    public class OfficeFileManager
    {
        public static List<OfficeFile> GetOfficeFiles()
        {
            var files = new List<OfficeFile>();

            files.Add(new OfficeFile { FileID = "1", Title = "Word 文档", Image = "Assets/DocxIcon.ico" });
            files.Add(new OfficeFile { FileID = "2", Title = "Excel 工作表", Image = "Assets/XlsxIcon.ico" });
            files.Add(new OfficeFile { FileID = "3", Title = "PowerPoint 演示文稿", Image = "Assets/PptxIcon.ico" });

            return files;
        }
    }
}
