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

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinUI.Customs;

public sealed partial class MusicPreview : UserControl
{
    public MusicPreview()
    {
        InitializeComponent();
    }

    /* Methods */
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
            value.MediaPlayer.PlaybackSession.PlaybackStateChanged += (sender, args) =>
            {
                this.DispatcherQueue.TryEnqueue(() =>
                {
                    this.MusicStateSymbol.Symbol = value.MediaPlayer.PlaybackSession.PlaybackState switch
                    {
                        MediaPlaybackState.Playing => Symbol.Pause,
                        MediaPlaybackState.Paused => Symbol.Play,
                        _ => Symbol.Play
                    };
                });
            };
        }
    }
}
