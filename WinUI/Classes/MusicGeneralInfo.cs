using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace WinUI.Classes
{
    public class MusicGeneralInfo
    {
        public FileInfo FileInfo { get; private set; }
        public Uri FileUri { get; private set; }
        public MediaSource MediaSource { get; private set; }
        public MediaPlaybackItem PlaybackItem { get; private set; }
        public MusicController MusicController { get; private set; }
        public TagLib.File Media { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Artist { get; private set; } = string.Empty;
        public string Album { get; private set; } = string.Empty;

        public MusicGeneralInfo(FileInfo FileInfo, MusicController MusicController)
            => Initialize(FileInfo, MusicController);

        public MusicGeneralInfo(string Path, MusicController MusicController)
            => Initialize(new FileInfo(Path), MusicController);

        private void Initialize(FileInfo FileInfo, MusicController MusicController)
        {
            this.FileInfo = FileInfo;
            this.FileUri = new Uri(FileInfo.FullName);
            this.MediaSource = MediaSource.CreateFromUri(this.FileUri);
            this.PlaybackItem = new MediaPlaybackItem(this.MediaSource);
            this.MusicController = MusicController;
            this.Media = TagLib.File.Create(FileInfo.FullName);
            this.Title = Media.Tag.Title ?? FileInfo.Name;
            this.Artist = Media.Tag.FirstPerformer ?? "Unknown Artist";
            this.Album = Media.Tag.Album ?? "Unknown Album";
        }
    }
}
