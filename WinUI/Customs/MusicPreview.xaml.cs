using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using WinUI.Classes;
using Windows.Media.Playback;
using Windows.Media.DialProtocol;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinUI.Customs;

public sealed partial class MusicPreview : UserControl
{
    public MusicPreview()
    {
        InitializeComponent();
        TitleScrollViewer_RunAutoHorizontalScroll();
    }

    /* Methods */
    private async void TitleScrollViewer_RunAutoHorizontalScroll()
    {
        double CurrentScrollPosition = 0;
        double Velocity = 5;
        double Direction = 1;

        while (true)
        {
            await Task.Delay(50);
            if (!this.TitleScrollViwer.IsLoaded)
                return;

            if (CurrentScrollPosition >= TitleScrollViwer.ScrollableWidth)
            {
                await Task.Delay(1000);
                Direction = -1;
            }
            else if (CurrentScrollPosition <= 0)
            {
                await Task.Delay(1000);
                Direction = 1;
            }

            CurrentScrollPosition = Math.Min(CurrentScrollPosition + Velocity * Direction, TitleScrollViwer.ScrollableWidth);
            TitleScrollViwer.ScrollToHorizontalOffset(CurrentScrollPosition);
        }
    }

    private void NextMusic_ButtonClick(object sender, RoutedEventArgs e)
    {
        if (MusicController.CurrentMusicInfo is null)
            return;

        MusicController.PlayNext();
    }

    private void PreviousMusic_ButtonClick(object sender, RoutedEventArgs e)
    {
        if (MusicController.CurrentMusicInfo is null)
            return;

        MusicController.PlayPrevious();
    }

    private async void ToggleMusic_ButtonClick(object sender, RoutedEventArgs e)
    {
        if (MusicController?.CurrentMusicInfo is null)
            return;

        MusicController.ToggleMusic(MusicController.CurrentMusicInfo);
    }

    private void CurrentMusicPositionSlider_FocusEngaged(object sender, RangeBaseValueChangedEventArgs args)
    {
        MediaPlayer MediaPlayer = MusicController.MediaPlayer;
        MediaPlaybackSession PlaybackSession = MediaPlayer.PlaybackSession;
        bool IsMusicPlaying = PlaybackSession.PlaybackState == MediaPlaybackState.Playing;

        if (sender is not Slider Slider)
            return;

        Debug.WriteLine($"Slider: {Slider.Value} | PlaybackSession: {PlaybackSession.Position.TotalSeconds}");
        if ((int)PlaybackSession.Position.TotalSeconds == (int)Slider.Value)
            return;

        MusicController.PauseMusic();
        MediaPlayer.PlaybackSession.Position = new(0, 0, (int)Slider.Value);
    }

    /* Dependency Properties */
    public static readonly DependencyProperty MusicControllerProperty = DependencyProperty.Register(
        nameof(MusicController),
        typeof(MusicController),
        typeof(MusicPreview),
        new(null));

    public MusicController MusicController
    {
        get => (MusicController)GetValue(MusicControllerProperty);
        set
        {
            SetValue(MusicControllerProperty, value);
            MediaPlaybackSession NewPlaybackSession = value.MediaPlayer.PlaybackSession;

            NewPlaybackSession.PlaybackStateChanged += (sender, args) =>
            {
                MediaPlaybackState PlaybackState = sender.PlaybackState;

                this.DispatcherQueue.TryEnqueue(() =>
                {
                    this.MusicStateSymbol.Symbol = PlaybackState switch
                    {
                        MediaPlaybackState.Playing => Symbol.Pause,
                        MediaPlaybackState.Paused => Symbol.Play,
                        _ => Symbol.Play
                    };

                    /*this.MediaPlayerStatusTitle.Text = PlaybackState switch
                    {
                        MediaPlaybackState.Paused => "Paused...",
                        MediaPlaybackState.Playing => "Now Playing",
                        MediaPlaybackState.Opening => "Opening...",
                        _ => "? :P"
                    };*/
                });
            };

            NewPlaybackSession.PositionChanged += (sender, args) =>
            {
                TimeSpan CurrentPosition = sender.Position;
                this.DispatcherQueue.TryEnqueue(() =>
                {
                    this.CurrentMusicPosition.Text = CurrentPosition.ToString(@"hh\:mm\:ss");
                    this.CurrentMusicPositionSlider.Value = CurrentPosition.TotalSeconds;
                });
            };
        }
    }
}
