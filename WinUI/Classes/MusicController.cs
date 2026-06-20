using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Windows.Media.Playback;

namespace WinUI.Classes
{
    public class NewMusicSelectedEventArgs(MusicGeneralInfo? NewMusicInfo, MusicGeneralInfo? OldMusicInfo) : EventArgs
    {
        public readonly MusicGeneralInfo? NewMusicInfo = NewMusicInfo;
        public readonly MusicGeneralInfo? OldMusicInfo = OldMusicInfo;
    }

    public partial class MusicController : ObservableObject
    {
        public event EventHandler<NewMusicSelectedEventArgs>? NewMusicSelected;

        public ObservableCollection<MusicGeneralInfo> MusicsList { get; } = [];
        public readonly MediaPlayer MediaPlayer = new();
        public MediaPlaybackList PlaybackList { get; } = new();

        [ObservableProperty]
        public partial MusicGeneralInfo? CurrentMusicInfo { get; set; } = null;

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

            MusicGeneralInfo? OldMusicInfo = this.CurrentMusicInfo;
            CurrentMusicInfo = MusicGeneralInfo;

            OnNewMusicSelected(OldMusicInfo);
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
            MediaPlayer.Pause();
            MediaPlayer.PlaybackSession.Position = TimeSpan.Zero;

            MusicGeneralInfo? OldMusicInfo = this.CurrentMusicInfo;
            CurrentMusicInfo = null;

            OnNewMusicSelected(OldMusicInfo);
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

        protected virtual void OnNewMusicSelected(MusicGeneralInfo? OldMusicInfo)
            => this.NewMusicSelected?.Invoke(this, new(this.CurrentMusicInfo, OldMusicInfo));
    }
}