using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using WinUI.Classes;
using Windows.ApplicationModel.DataTransfer;
using Windows.System;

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

    private void MusicCollection_DragOver(object sender, DragEventArgs e)
    {
        if (e.DataView.Properties.ContainsKey("MusicGeneralInfo"))
            e.AcceptedOperation = DataPackageOperation.Move;
        else
            e.AcceptedOperation = DataPackageOperation.None;
    }

    private async void MusicCollection_Drop(object sender, DragEventArgs e)
    {
        if (this.MusicCollection is null)
            return;

        object? DroppedObject = null;
        if (!e.DataView.Properties.TryGetValue("MusicGeneralInfo", out DroppedObject))
            return;

        if (DroppedObject is MusicGeneralInfo MusicInfo)
            this.MusicCollection.AddMusic(MusicInfo);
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