using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using Windows.Media.Playback;
using Windows.Media.Core;
using WinUI.Classes;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinUI.Customs;

public sealed partial class MusicItem : UserControl
{
    public MusicItem()
    {
        InitializeComponent();
    }

    /* Methods */

    private void MusicItem_Tapped(object sender, TappedRoutedEventArgs e)
        => this.MusicInfo.MusicController?.ToggleMusic(this.MusicInfo);

    private void MusicItem_RightTapped(object sender, RightTappedRoutedEventArgs e)
    {
        ControlsPopup.IsOpen = false;

        Point MousePosition = e.GetPosition(sender as UIElement);
        ControlsPopup.HorizontalOffset = MousePosition.X - 20;
        ControlsPopup.VerticalOffset = MousePosition.Y - 20;

        ControlsPopup.IsOpen = true;
    }

    private void CloseControlsPopup_ButtonClick(object sender, RoutedEventArgs e)
        => ControlsPopup.IsOpen = false;

    private void Delete_ButtonClick(object sender, RoutedEventArgs e)
    {
        this.MusicInfo.Delete();

        if (this.Parent is not Panel Panel)
            return;

        Panel.Children.Remove(this);
    }

    private void MusicControllerPlaybackStateChanged(MediaPlaybackSession Sender, object Args)
    {
        this.DispatcherQueue.TryEnqueue(() =>
        {
            if (this.MusicInfo.MusicController.CurrentMusicInfo != this.MusicInfo)
            {
                VisualStateManager.GoToState(this, "NormalState", true);
                return;
            }

            switch (Sender.PlaybackState)
            {
                case MediaPlaybackState.Playing:
                    VisualStateManager.GoToState(this, "CurrentlyPlaying", true);
                    break;

                case MediaPlaybackState.Paused:
                    VisualStateManager.GoToState(this, "CurrentlyPaused", true);
                    break;
            }
            //Debug.WriteLine($"Current State: {VisualStateManager.get}");
        });
    }

    /* Dependency properties */
    public static readonly DependencyProperty MusicInfoProperty = DependencyProperty.Register(
        nameof(MusicInfo),
        typeof(MusicGeneralInfo),
        typeof(MusicItem),
        new PropertyMetadata(null));

    public MusicGeneralInfo MusicInfo
    {
        get => (MusicGeneralInfo)GetValue(MusicInfoProperty);
        set
        {
            SetValue(MusicInfoProperty, value);

            MediaPlayer OldMediaPlayer = this.MusicInfo.MusicController.MediaPlayer;
            MediaPlayer NewMediaPlayer = value.MusicController.MediaPlayer;

            NewMediaPlayer.PlaybackSession.PlaybackStateChanged += MusicControllerPlaybackStateChanged;
            //OldMediaPlayer.PlaybackSession.PlaybackStateChanged -= MusicControllerPlaybackStateChanged;
        }
    }
}
