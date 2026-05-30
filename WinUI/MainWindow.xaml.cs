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
using WinUI.Classes;
using CommunityToolkit.Mvvm.ComponentModel;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinUI
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MusicController MusicController { get; } = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void GetMultipleMusicItems(object sender, RoutedEventArgs e)
        {
            if (sender is not Button Button)
                return;

            var Picker = new FileOpenPicker(Button.XamlRoot.ContentIslandEnvironment.AppWindowId);
            Picker.CommitButtonText = "Select musics files";
            
            Picker.SuggestedStartLocation = PickerLocationId.MusicLibrary;

            var Files = await Picker.PickMultipleFilesAsync();

            if (Files.Count == 0)
                return;

            foreach (PickFileResult? File in Files)
            {
                MusicGeneralInfo MusicItemInfo = new(File.Path, MusicController);
                if (MusicController.MusicsList.Any(x => x.FileUri == MusicItemInfo.FileUri))
                    continue;

                MusicController.AddMusic(MusicItemInfo);
            }
        }
    }
}
