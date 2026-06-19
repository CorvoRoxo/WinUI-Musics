using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinUI.Classes
{
    public partial class MusicCollection : ObservableObject
    {
        [ObservableProperty]
        public partial string Title { get; set; } = "My Musics";

        public readonly DateTime CreationDate = DateTime.Now;

        public ObservableCollection<MusicGeneralInfo> Musics { get; private set; } = []; 

        public void AddMusic(MusicGeneralInfo MusicInfo)
        {
            if (Musics.Contains(MusicInfo))
                return;

            Musics.Add(MusicInfo);
            MusicInfo.ChangeParent(this.Musics);

            MusicInfo.Deleted += OnMusicDeleted;
            MusicInfo.ParentChanged += OnMusicParentChanged;

            Debug.WriteLine($"'{MusicInfo.Title}' added to collection '{this.Title}'");
        }

        public void Delete()
        {
            try
            {
                foreach (MusicGeneralInfo Music in this.Musics.ToList())
                   Music.Delete();

                Title = "";
                Debug.WriteLine($"Collection deleted................w");
            }
            catch (Exception e)
            {
                Debug.WriteLine(e);
            }
        }

        private void OnMusicDeleted(object? sender, EventArgs e)
        {
            if (sender is not MusicGeneralInfo Music || !this.Musics.Contains(Music))
                return;

            Music.Deleted -= OnMusicDeleted;
            Music.ParentChanged -= OnMusicParentChanged;
            this.Musics.Remove(Music);

            Debug.WriteLine($"Music deleted from MusicCollection :T");
        }

        private void OnMusicParentChanged(object? sender, EventArgs e)
        {
            if (sender is not MusicGeneralInfo Music)
                return;

            Music.Deleted -= OnMusicDeleted;
            Music.ParentChanged -= OnMusicParentChanged;
            this.Musics.Remove(Music);

            Debug.WriteLine($"Music's parent changed, removed from collection '{this.Title}'");
        }
    }
}
