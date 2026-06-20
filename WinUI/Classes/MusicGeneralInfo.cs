using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using TagLib;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace WinUI.Classes
{
    public class MusicGeneralInfo
    {
        public IList<MusicGeneralInfo> Parent { get; set; } = new List<MusicGeneralInfo>();
        public FileInfo FileInfo { get; private set; }
        public Uri FileUri { get; private set; }
        public MediaSource MediaSource { get; private set; }
        public MediaPlaybackItem PlaybackItem { get; private set; }
        public MusicController MusicController { get; private set; }
        public TagLib.File Media { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public TimeSpan DurationTimeSpan { get; private set; }
        public string FormatedDuration { get; private set; }
        public string Artist { get; private set; } = string.Empty;
        public string Album { get; private set; } = string.Empty;
        public IPicture? FrontCover { get; private set; }

        /* Events */
        public event EventHandler? Deleted;
        public event EventHandler? ParentChanged;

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
            this.DurationTimeSpan = Media.Properties.Duration;
            this.FormatedDuration = DurationTimeSpan.ToString(@"hh\:mm\:ss");
            this.Artist = Media.Tag.FirstPerformer ?? "Unknown Artist";
            this.Album = Media.Tag.Album ?? "Unknown Album";
            this.FrontCover = GetFrontCover();

            Debug.WriteLine($"New MusicInfo created: '{this.Title}'");
        }

        public IPicture? GetFrontCover()
            => this.Media.Tag.Pictures.FirstOrDefault(Picture => Picture.Type == PictureType.FrontCover);

        public void ChangeParent(IList<MusicGeneralInfo> NewParent)
        {
            this.Parent.Remove(this);
            this.Parent = NewParent;

            OnParentChanged(EventArgs.Empty);
            Debug.WriteLine($"MusicInfo's parent changed.");
        }

        public void Delete()
        {
            Debug.WriteLine($"Deleting {this.Title}'s MusicInfo... :p");

            this.Title = string.Empty;
            this.DurationTimeSpan = TimeSpan.Zero;
            this.FormatedDuration = string.Empty;
            this.Artist = string.Empty;
            this.Album = string.Empty;

            OnDeleted(EventArgs.Empty);
        }

        protected virtual void OnDeleted(EventArgs e)
            => Deleted?.Invoke(this, e);

        protected virtual void OnParentChanged(EventArgs e)
            => ParentChanged?.Invoke(this, e);
    }
}