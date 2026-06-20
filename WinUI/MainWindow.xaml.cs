using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Linq;
using Microsoft.Windows.Storage.Pickers;
using System.Collections.ObjectModel;
using WinUI.Classes;
using Windows.ApplicationModel.DataTransfer;
using System.Diagnostics;

namespace WinUI
{
    public sealed partial class MainWindow : Window
    {
        public MusicController MusicController { get; } = new();
        public ObservableCollection<MusicCollection> MusicCollections { get; } = new();
        public ObservableCollection<MusicGeneralInfo> SeparateMusics { get; } = new();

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

            foreach (PickFileResult? File in Files)
            {
                MusicGeneralInfo MusicItemInfo = new(File.Path, MusicController);
                if (MusicController.MusicsList.Any(x => x.FileUri == MusicItemInfo.FileUri))
                    continue;

                MusicController.AddMusic(MusicItemInfo);
                SeparateMusics.Add(MusicItemInfo);
                MusicItemInfo.ChangeParent(SeparateMusics);
            }
        }

        private void DeleteAllMusics_ButtonClick(object sender, RoutedEventArgs e)
        {
            foreach (MusicGeneralInfo MusicInfo in SeparateMusics.ToList())
            {
                MusicInfo.Delete();
                SeparateMusics.Remove(MusicInfo);
            }
        }

        private void CreateNewCollection_ButtonClick(object sender, RoutedEventArgs e)
        {
            MusicCollection NewMusicCollection = new();
            MusicCollections.Add(NewMusicCollection);

            Debug.WriteLine($"New MusicCollection created: '{NewMusicCollection.Title}'");
        }

        private void SeparateMusics_Drop(object sender, DragEventArgs e)
        {
            object? DroppedObject = null;
            if (!e.DataView.Properties.TryGetValue("MusicGeneralInfo", out DroppedObject))
                return;

            if (DroppedObject is not MusicGeneralInfo MusicInfo)
                return;

            SeparateMusics.Add(MusicInfo);
            MusicInfo.ChangeParent(SeparateMusics);
        }

        private void SeparateMusics_DragOver(object sender, DragEventArgs e)
        {
            if (e.DataView.Properties.ContainsKey("MusicGeneralInfo"))
                e.AcceptedOperation = DataPackageOperation.Move;
            else
                e.AcceptedOperation = DataPackageOperation.None;
        }
    }
}