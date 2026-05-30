using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Media.Core;

namespace WinUI.Classes
{
    public class MusicFileInfo
    {
        public Uri Uri { get; set; }
        public FileInfo FileInfo { get; set; }
        public MediaSource MediaSource { get; set; }

        public MusicFileInfo(string FilePath)
        {
            this.FileInfo = new FileInfo(FilePath);
            this.Uri = new Uri(FilePath);
            this.MediaSource = MediaSource.CreateFromUri(this.Uri);
        }

        public MusicFileInfo(FileInfo FileInfo)
        {
            this.FileInfo = FileInfo; 
            this.Uri = new Uri(FileInfo.FullName);
            this.MediaSource = MediaSource.CreateFromUri(this.Uri);
        }

        public MusicFileInfo(Uri Uri)
        {
            this.Uri = Uri;
            this.FileInfo = new FileInfo(Uri.LocalPath);
            this.MediaSource = MediaSource.CreateFromUri(this.Uri);
        }

        public MusicFileInfo(MediaSource MediaSource)
        {
            this.MediaSource = MediaSource;
            this.Uri = MediaSource.Uri;
            this.FileInfo = new FileInfo(this.Uri.LocalPath);
        }
    }
}
