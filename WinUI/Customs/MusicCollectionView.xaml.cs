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
using System.Runtime.CompilerServices;
using WinUI.Classes;
using System.Collections.ObjectModel;
using Microsoft.UI.Xaml.Documents;
using Windows.ApplicationModel.DataTransfer;
using System.Diagnostics;
using Windows.System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinUI.Customs;

public sealed partial class MusicCollectionView : UserControl
{
    public MusicCollectionView()
    {
        InitializeComponent();
    }

    /* Methods */
    private void CollapseItems_ButtonClick(object sender, RoutedEventArgs e)
    {
        this.IsItemsCollapsed = !this.IsItemsCollapsed;
        CollapsedStateIcon.Glyph = this.IsItemsCollapsed ? "\uE70E" : "\uE70D";

        MusicsListView.Visibility = this.IsItemsCollapsed ? Visibility.Collapsed : Visibility.Visible;
    }

    private void DeleteCollection_ButtonClick(object sender, RoutedEventArgs e)
    {
        if (this.MusicCollection is null || this.Parent is null)
            return;

        MusicCollection.Delete();

        if (this.Parent is Panel Panel)
            Panel.Children.Remove(this);
    }

    private void MusicItem_DragStarting(UIElement sender, DragStartingEventArgs args)
    {
        if (sender is not MusicItem MusicItem || MusicItem.MusicInfo is null)
            return;

        MusicGeneralInfo MusicInfo = MusicItem.MusicInfo;

        args.Data.Properties.Add("MusicGeneralInfo", MusicInfo);
        args.AllowedOperations = DataPackageOperation.Move;
    }

    private void TitleTextBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Space || sender is not TextBox TextBox)
            return;

        e.Handled = true;

        int CaretIndex = TextBox.SelectionStart;
        TextBox.Text = TextBox.Text.Insert(CaretIndex, " ");
        TextBox.SelectionStart = CaretIndex + 1;
    }

    /* Properties */
    public static readonly DependencyProperty MusicCollectionProperty = DependencyProperty.Register(
        nameof(MusicCollection),
        typeof(MusicCollection),
        typeof(MusicCollectionView),
        new PropertyMetadata(null)
    );

    public MusicCollection MusicCollection
    {
        get => (MusicCollection)GetValue(MusicCollectionProperty);
        set => SetValue(MusicCollectionProperty, value);
    }

    public static readonly DependencyProperty ParentViewProperty = DependencyProperty.Register(
        nameof(ParentView),
        typeof(Panel),
        typeof(MusicCollectionView),
        new PropertyMetadata(null)
    );

    public Panel ParentView
    {
        get => (Panel)GetValue(ParentViewProperty);
        set => SetValue(ParentViewProperty, value);
    }

    public static readonly DependencyProperty IsItemsCollapsedProperty = DependencyProperty.Register(
        nameof(IsItemsCollapsed),
        typeof(bool),
        typeof(MusicCollection),
        new PropertyMetadata(false)
    );

    public bool IsItemsCollapsed
    {
        get => (bool)GetValue(IsItemsCollapsedProperty);
        set => SetValue(IsItemsCollapsedProperty, value);
    }
}
