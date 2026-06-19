using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage.Streams;

namespace WinUI.Classes
{
    public partial class MusicController : ObservableObject
    {
        public ObservableCollection<MusicGeneralInfo> MusicsList { get; } = [];
        public readonly MediaPlayer MediaPlayer = new();
        public MediaPlaybackList PlaybackList { get; } = new();

        [ObservableProperty]
        public partial MusicGeneralInfo? CurrentMusicInfo { get; set; } = null;
  
        public TimeSpan? CurrentPlaybackSessionPosition => MediaPlayer.PlaybackSession.Position;

        public void AddMusic(MusicGeneralInfo MusicInfo)
        {
            MusicsList.Add(MusicInfo);
            PlaybackList.Items.Add(MusicInfo.PlaybackItem);
            
            MusicInfo.Deleted += OnMusicDeleted;
        }
        
        public void RemoveMusic(MusicGeneralInfo MusicInfo)
            => MusicInfo.Delete();

        public void PlayNext()
        {
            if (PlaybackList.Items.Count == 0 || CurrentMusicInfo is null)
                return;

            int CurrentMusicIndex = PlaybackList.Items.IndexOf(CurrentMusicInfo.PlaybackItem);
            if (CurrentMusicIndex + 1 >= PlaybackList.Items.Count)
                CurrentMusicIndex = -1;

            MusicGeneralInfo NextMusicSource = MusicsList[CurrentMusicIndex + 1];
            PlayMusic(NextMusicSource);

            Debug.WriteLine($"Next: {NextMusicSource.FileInfo.FullName}");
        }

        public void PlayPrevious()
        {
            if (PlaybackList.Items.Count == 0 || CurrentMusicInfo is null)
                return;

            int CurrentMusicIndex = PlaybackList.Items.IndexOf(CurrentMusicInfo.PlaybackItem);
            if (CurrentMusicIndex - 1 <= -1)
                CurrentMusicIndex = PlaybackList.Items.Count;

            MusicGeneralInfo NextMusicSource = MusicsList[CurrentMusicIndex - 1];
            PlayMusic(NextMusicSource);

            Debug.WriteLine($"Previous: {NextMusicSource.FileInfo.FullName}");
        }

        public async void PlayMusic(MusicGeneralInfo MusicGeneralInfo)
        {
            MediaPlayer.SetUriSource(MusicGeneralInfo.FileUri);
            MediaPlayer.Play();

            CurrentMusicInfo = MusicGeneralInfo;
            Debug.WriteLine($"[PlayMusic] MediaPlayer.Source: {(MediaPlayer.PlaybackSession.PlaybackState)}");
        }

        public void PauseMusic()
        {
            if (MediaPlayer.PlaybackSession.PlaybackState != MediaPlaybackState.Playing)
                return;

            MediaPlayer.Pause();
        }

        public void StopMusic()
        {
            if (MediaPlayer.PlaybackSession.PlaybackState != MediaPlaybackState.Playing)
                return;

            MediaPlayer.Pause();
            MediaPlayer.PlaybackSession.Position = TimeSpan.Zero;
            CurrentMusicInfo = null;
        }

        public void ToggleMusic(MusicGeneralInfo MusicInfo)
        {
            if (MusicInfo != CurrentMusicInfo)
            {
                PlayMusic(MusicInfo);
                return;
            }

            switch (MediaPlayer.PlaybackSession.PlaybackState)
            {
                case MediaPlaybackState.Playing:
                    PauseMusic();
                    break;

                case MediaPlaybackState.Paused:
                    MediaPlayer.Play();
                    break;
            }

            Debug.WriteLine($"MediaPlayer State: {MediaPlayer.PlaybackSession.PlaybackState}");
        }

        private void OnMusicDeleted(object? sender, EventArgs e)
        {
            if (sender is not MusicGeneralInfo MusicInfo)
                return;

            MusicsList.Remove(MusicInfo);
            PlaybackList.Items.Remove(MusicInfo.PlaybackItem);

            if (CurrentMusicInfo == MusicInfo)
                this.StopMusic();

            Debug.WriteLine($"Music deleted from MusicController :O");
        }
    }
}