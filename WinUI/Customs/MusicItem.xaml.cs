using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.Media.Playback;
using WinUI.Classes;

namespace WinUI.Customs;

public sealed partial class MusicItem : UserControl
{
    public MusicItem()
    {
        InitializeComponent();
        VisualStateManager.GoToState(this, "NormalState", true);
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

    private void MusicItem_DragStarting(UIElement sender, DragStartingEventArgs args)
    {
        if (this.MusicInfo is null)
            return;

        args.Data.Properties.Add("MusicGeneralInfo", this.MusicInfo);
        args.Data.RequestedOperation = DataPackageOperation.Move;
    }

    private void OnMusicControllerPlaybackStateChanged(MediaPlaybackSession Sender, object Args)
        => this.DispatcherQueue.TryEnqueue(UpdatePlaybackStateUI);

    private void UpdatePlaybackStateUI()
    {
        if (this.MusicInfo is null)
            return;

        if (this.MusicInfo.MusicController.CurrentMusicInfo != this.MusicInfo)
        {
            VisualStateManager.GoToState(this, "NormalState", true);
            return;
        }

        switch (this.MusicInfo.MusicController.MediaPlayer.PlaybackSession.PlaybackState)
        {
            case MediaPlaybackState.Playing:
                VisualStateManager.GoToState(this, "CurrentlyPlaying", true);
                break;

            case MediaPlaybackState.Paused:
                VisualStateManager.GoToState(this, "CurrentlyPaused", true);
                break;

            default:
                VisualStateManager.GoToState(this, "NormalState", true);
                break;
        }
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
            var OlderMusicinfo = this.MusicInfo;

            SetValue(MusicInfoProperty, value);
            UpdatePlaybackStateUI();

            value.MusicController.MediaPlayer.PlaybackSession.PlaybackStateChanged += OnMusicControllerPlaybackStateChanged;

            if (OlderMusicinfo is not null)
                OlderMusicinfo.MusicController.MediaPlayer.PlaybackSession.PlaybackStateChanged -= OnMusicControllerPlaybackStateChanged;
        }
    }
}
