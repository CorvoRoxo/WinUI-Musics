using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Media.Playback;
using Windows.Storage.Streams;
using WinUI.Classes;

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

        await Task.Delay(6000);
        while (true)
        {
            await Task.Delay(50);
            if (!this.TitleScrollViwer.IsLoaded)
                break;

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

            //Debug.WriteLine($"Moving Horizontal Scroll To: {CurrentScrollPosition} (meow)");
        }
        //Debug.WriteLine("Stopped running horizontal scroll (woof woof)");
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

    private void OnPlaybackStateChanged(MediaPlaybackSession Sender, object Args)
    {
        this.DispatcherQueue.TryEnqueue(() =>
        {
            this.MusicStateSymbol.Symbol = Sender.PlaybackState switch
            {
                MediaPlaybackState.Playing => Symbol.Pause,
                MediaPlaybackState.Paused => Symbol.Play,
                _ => Symbol.Play
            };
        });
    }

    private void OnPlaybackPositionChanged(MediaPlaybackSession Sender, object Args)
    {
        this.DispatcherQueue.TryEnqueue(() =>
        {
            TimeSpan CurrentPosition = Sender.Position;

            this.CurrentMusicPosition.Text = CurrentPosition.ToString(@"hh\:mm\:ss");
            this.CurrentMusicPositionSlider.Value = CurrentPosition.TotalSeconds;
        });
    }

    private async void OnNewMusicSelected(object? Sender, NewMusicSelectedEventArgs Args)
    {
        this.DispatcherQueue.TryEnqueue(async () =>
        {
            byte[] ImageBytes = Args.NewMusicInfo?.FrontCover?.Data.ToArray() ?? new byte[0];

            BitmapImage FrontCoverImage = new(new Uri("ms-appx:///Assets/NoMusicPlaceholder.jpg"));
            if (ImageBytes.Length > 0)
                FrontCoverImage = await GetFrontCoverImageFromBytes(ImageBytes);


            this.FrontCover.Source = FrontCoverImage;
        });
    }

    private async Task<BitmapImage> GetFrontCoverImageFromBytes(byte[] ImageBytes)
    {
        if (ImageBytes is null || ImageBytes.Length == 0)
            return new();

        BitmapImage BitmapImage = new();
        using (InMemoryRandomAccessStream Stream = new())
        {
            await Stream.WriteAsync(ImageBytes.AsBuffer());
            Stream.Seek(0);

            await BitmapImage.SetSourceAsync(Stream);
        }

        return BitmapImage;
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
            MusicController? OldMusicController = this.MusicController;
            MediaPlaybackSession? OldPlaybackSession = OldMusicController?.MediaPlayer.PlaybackSession;
            MediaPlaybackSession NewPlaybackSession = value.MediaPlayer.PlaybackSession;

            SetValue(MusicControllerProperty, value);
            value.NewMusicSelected += OnNewMusicSelected;

            NewPlaybackSession.PlaybackStateChanged += OnPlaybackStateChanged;
            NewPlaybackSession.PositionChanged += OnPlaybackPositionChanged;

            if (OldMusicController is not null)
                OldMusicController.NewMusicSelected -= OnNewMusicSelected;

            if (OldPlaybackSession is not null)
            {
                OldPlaybackSession.PlaybackStateChanged -= OnPlaybackStateChanged;
                OldPlaybackSession.PositionChanged -= OnPlaybackPositionChanged;
            }
        }
    }
}
