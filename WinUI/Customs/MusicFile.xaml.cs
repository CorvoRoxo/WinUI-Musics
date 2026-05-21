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

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinUI.Customs;

public class MusicToggledEventArgs : EventArgs
{
    public FileInfo FileInfo { get; }
    public MusicToggledEventArgs(FileInfo fileInfo)
        => FileInfo = fileInfo;
}

public delegate void MusicToggleEventHandler(object sender, MusicToggledEventArgs e);

public sealed partial class MusicFile : UserControl
{
    public MusicFile()
    {
        InitializeComponent();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        this.IsPaused = !this.IsPaused;
        MusicToggled?.Invoke(this, new(this.FileInfo));

        this.ToggleMusicButton.Content = this.IsPaused ? "Play" : "Pause";
    }

    public event MusicToggleEventHandler MusicToggled;

    public static readonly DependencyProperty FileInfoProperty = DependencyProperty.Register(
        nameof(FileInfo),
        typeof(FileInfo),
        typeof(MusicFile),
        new PropertyMetadata(null));

    public FileInfo FileInfo
    {
        get => (FileInfo)GetValue(FileInfoProperty);
        set
        {
            SetValue(FileInfoProperty, value);
            FileUri = new(value.FullName);
        }
    }

    public Uri FileUri { get; private set; }

    public static readonly DependencyProperty IsPausedProperty = DependencyProperty.Register(
        nameof(IsPaused),
        typeof(bool),
        typeof(MusicFile),
        new(false));

    public bool IsPaused
    {
        get => (bool)GetValue(IsPausedProperty);
        private set => SetValue(IsPausedProperty, value);
    }

}
