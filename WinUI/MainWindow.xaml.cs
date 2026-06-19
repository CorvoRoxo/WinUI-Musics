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
using Windows.ApplicationModel.DataTransfer;
using System.Diagnostics;
using Windows.ApplicationModel.Search;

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

            if (Files.Count == 0)
                return;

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

        private void CreateNewCollection_ButtonClick(object sender, RoutedEventArgs e)
        {
            MusicCollection NewMusicCollection = new();
            MusicCollections.Add(NewMusicCollection);

            Debug.WriteLine($"New MusicCollection created: '{NewMusicCollection.Title}'");
        }

        private void MusicItem_DragStarting(UIElement sender, DragStartingEventArgs args)
        {
            if (sender is not MusicItem MusicItem)
                return;

            args.Data.Properties.Add("MusicGeneralInfo", MusicItem.MusicInfo);
            args.Data.RequestedOperation = DataPackageOperation.Move;
        }

        private void MusicCollection_DragOver(object sender, DragEventArgs e)
        {
           if (e.DataView.Properties.ContainsKey("MusicGeneralInfo"))
                e.AcceptedOperation = DataPackageOperation.Move;
           else
                e.AcceptedOperation = DataPackageOperation.None;
        }

        private async void MusicCollection_Drop(object sender, DragEventArgs e)
        {
            if (sender is not MusicCollectionView MusicCollectionView)
                return;

            if (MusicCollectionView.MusicCollection is null)
                return;

            object? DroppedObject = null;
            if (!e.DataView.Properties.TryGetValue("MusicGeneralInfo", out DroppedObject))
                return;

            if (DroppedObject is MusicGeneralInfo MusicInfo)
            {
                MusicCollection MusicCollection = MusicCollectionView.MusicCollection;
                MusicCollection.AddMusic(MusicInfo);
            }
        }

        private void PickedMusicFilesListContainer_Drop(object sender, DragEventArgs e)
        {
            object? DroppedObject = null;
            if (!e.DataView.Properties.TryGetValue("MusicGeneralInfo", out DroppedObject))
                return;

            if (DroppedObject is not MusicGeneralInfo MusicInfo)
                return;

            SeparateMusics.Add(MusicInfo);
            MusicInfo.ChangeParent(SeparateMusics);
        }

        private void PickedMusicFilesListContainer_DragOver(object sender, DragEventArgs e)
        {
            if (e.DataView.Properties.ContainsKey("MusicGeneralInfo"))
                e.AcceptedOperation = DataPackageOperation.Move;
            else
                e.AcceptedOperation = DataPackageOperation.None;
        }

        private void OnMusicParentChanged(object? Sender, EventArgs e)
        {
            if (Sender is not MusicGeneralInfo MusicInfo)
                return;

            SeparateMusics.Remove(MusicInfo);
        }
    }
}
