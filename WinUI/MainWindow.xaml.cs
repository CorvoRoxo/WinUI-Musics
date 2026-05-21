using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml.Documents;
using Microsoft.Windows.Storage.Pickers;
using System.Collections.ObjectModel;
using Windows.Media.Playback;
using Windows.Media.Core;
using WinUI.Customs;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinUI
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public ObservableCollection<FileInfo> PickedMusicFiles { get; set; } = [];

        public MediaPlayer MainMediaPlayer { get; set; } = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void GetMultipleMusicFiles(object sender, RoutedEventArgs e)
        {
            if (sender is not Button Button)
                return;

            var Picker = new FileOpenPicker(Button.XamlRoot.ContentIslandEnvironment.AppWindowId);
            Picker.CommitButtonText = "Select musics files";
            Picker.FileTypeFilter.Add(".mp3");
            Picker.FileTypeFilter.Add(".aac");
            Picker.FileTypeFilter.Add(".ogg");
            Picker.SuggestedStartLocation = PickerLocationId.MusicLibrary;

            var Files = await Picker.PickMultipleFilesAsync();

            if (Files.Count == 0)
            {
                return;
            }

            foreach (var File in Files)
            {
                FileInfo PickedFileInfo = new FileInfo(File.Path);
                if (PickedMusicFiles.Any(Item => Item.FullName == PickedFileInfo.FullName))
                    continue;

                PickedMusicFiles.Add(PickedFileInfo);
            }
        }

        private void MusicFile_MusicToggled(object sender, MusicToggledEventArgs e)
        {
            MusicFile MusicFile = sender as MusicFile;
            Uri MusicUri = MusicFile.FileUri;
            MediaSource? CurrentMusicPlaying = MainMediaPlayer.Source as MediaSource;
            
            if (CurrentMusicPlaying != null && CurrentMusicPlaying.Uri == MusicUri)
            {
                if (MainMediaPlayer.CurrentState == MediaPlayerState.Playing)
                    MainMediaPlayer.Pause();
                else
                    MainMediaPlayer.Play();
                return;
            }

            MainMediaPlayer.Source = MediaSource.CreateFromUri(MusicUri);
            MainMediaPlayer.Play();
        }
    }
}
