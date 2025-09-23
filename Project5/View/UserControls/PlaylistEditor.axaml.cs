using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using DialogHostAvalonia;
using Project5.Controller;
using Project5.Controller.Helper;
using Project5.Controller.Utils;
using Project5.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Project5.View.UserControls;

public partial class PlaylistEditor : UserControl
{
    private int workingPlaylistIndex = -1;
    private BackgroundWorker backgroundWorker = new BackgroundWorker();
    private DoWorkEventHandler doWorkEvent = (object? sender, DoWorkEventArgs e) => { };

    public event EventHandler? PlayItem;
    public event EventHandler? LineUpItem;
    public event EventHandler? WorkStart;
    public event EventHandler? WorkComplete;

    public static readonly StyledProperty<bool> IsEditActivePlaylistProperty = AvaloniaProperty.Register<PlaylistEditor, bool>(nameof(IsEditActivePlaylist), false);
    public bool IsEditActivePlaylist
    {
        get
        {
            return GetValue(IsEditActivePlaylistProperty);
        }
        set
        {
            SetValue(IsEditActivePlaylistProperty, value);
            if (value)
            {
                EditPlaylistIndex = PlaylistHelper.ActivePlaylistIndex;
            }
        }
    }

    public static readonly StyledProperty<int> EditPlaylistIndexProperty = AvaloniaProperty.Register<PlaylistEditor, int>(nameof(EditPlaylistIndex), 0);
    public int EditPlaylistIndex
    {
        get
        {
            return GetValue(EditPlaylistIndexProperty);
        }
        set
        {
            SetValue(EditPlaylistIndexProperty, value);
            if (value != -1 && PlaylistHelper.Playlists.Count > value)
            {
                DataContext = PlaylistHelper.Playlists[value];
                dgPlaylist.ItemsSource = PlaylistHelper.Playlists[value].Items;
                separator.DataContext = PlaylistHelper.Playlists[value];
            }
        }
    }

    public bool IsWorking
    {
        get => backgroundWorker.IsBusy;
    }


    public PlaylistEditor()
    {
        InitializeComponent();
        backgroundWorker.WorkerSupportsCancellation = true;
    }

    private async void AddFile_Click(object sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel?.StorageProvider == null)
        {
            return;
        }
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = true,
            FileTypeFilter = MiscUtils.ParseFileTypeFilter(Project5App.Player.GetAllSupportedFileFilter(Language.Language.AllSupportedFile, Language.Language.AllFile))
        });
        if (files.Count > 0)
        {
            backgroundWorker.DoWork -= doWorkEvent;
            doWorkEvent = (sender, e) =>
            {
                if (e.Argument != null)
                {
                    IReadOnlyList<IStorageFile> files = (IReadOnlyList<IStorageFile>)e.Argument;
                    List<PlaylistItem> tempList = [];
                    foreach (var file in files)
                    {
                        if (backgroundWorker.CancellationPending)
                        {
                            break;
                        }
                        string? path = file?.Path?.LocalPath;
                        if (!string.IsNullOrEmpty(path))
                        {
                            Dispatcher.UIThread.Post(() =>
                            {
                                lbProgressStatus.Content = string.Format(Language.Language.MsgAddingFile, path);
                            });
                            AudioInfo audioInfo = AudioInfoHelper.GetAudioInfo(path);
                            tempList.Add(new PlaylistItem(path, AudioInfoHelper.GetDisplayTitle(audioInfo), audioInfo.Length));
                        }
                    }
                    Dispatcher.UIThread.Post(() => PlaylistHelper.Playlists[workingPlaylistIndex].Items.AddRange(tempList));
                    WorkComplete?.Invoke(this, new());
                }
                Dispatcher.UIThread.Post(() => { if (ProgressDialogHost.IsOpen) DialogHost.Close("ProgressDialogHost"); });
            };
            DialogHost.Show(Resources["ProgressView"]!, "ProgressDialogHost");
            backgroundWorker.DoWork += doWorkEvent;
            workingPlaylistIndex = EditPlaylistIndex;
            backgroundWorker.RunWorkerAsync(files);
            WorkStart?.Invoke(this, new());
        }
    }

    private async void AddFolder_Click(object sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel?.StorageProvider == null)
        {
            return;
        }
        var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            AllowMultiple = false,
        });
        if (folders.Count > 0)
        {
            backgroundWorker.DoWork -= doWorkEvent;
            var folder = folders[0];
            doWorkEvent = (sender, e) =>
            {
                if (e.Argument != null)
                {
                    IReadOnlyList<IStorageFolder> folder = (IReadOnlyList<IStorageFolder>)e.Argument;
                    List<PlaylistItem> tempList = [];
                    FileSearcher.SearchFiles(folder[0].Path.LocalPath.TrimEnd(), Project5App.Player.GetAllSupportedFileArray(), true, file =>
                    {
                        if (backgroundWorker.CancellationPending)
                        {
                            return false;
                        }
                        Dispatcher.UIThread.Post(() =>
                        {
                            lbProgressStatus.Content = string.Format(Language.Language.MsgAddingFile, System.IO.Path.GetFileName(file));
                        });
                        AudioInfo audioInfo = AudioInfoHelper.GetAudioInfo(file);
                        tempList.Add(new PlaylistItem(file, AudioInfoHelper.GetDisplayTitle(audioInfo), audioInfo.Length));
                        return true;
                    });
                    Dispatcher.UIThread.Post(() => PlaylistHelper.Playlists[workingPlaylistIndex].AddRange(tempList));
                    WorkComplete?.Invoke(this, new());
                }
                Dispatcher.UIThread.Post(() => { if (ProgressDialogHost.IsOpen) DialogHost.Close("ProgressDialogHost"); });
            };
            DialogHost.Show(Resources["ProgressView"]!, "ProgressDialogHost");
            backgroundWorker.DoWork += doWorkEvent;
            workingPlaylistIndex = EditPlaylistIndex;
            backgroundWorker.RunWorkerAsync(folders);
            WorkStart?.Invoke(this, new());
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        if (backgroundWorker.IsBusy)
        {
            backgroundWorker.CancelAsync();
        }
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        PlaylistHelper.Playlists[EditPlaylistIndex].Clear();
    }

    private void RemoveSelectedItemsButton_Click(object sender, RoutedEventArgs e)
    {
        var itemsToRemove = dgPlaylist.SelectedItems.Cast<PlaylistItem>().ToList();
        foreach (var item in itemsToRemove)
        {
            PlaylistHelper.Playlists[EditPlaylistIndex].Remove(item);
        }
    }

    private void KeepSelectedItemsButton_Click(object sender, RoutedEventArgs e)
    {
        var items = PlaylistHelper.Playlists[EditPlaylistIndex].Items.ToList();
        var selectedItems = dgPlaylist.SelectedItems.Cast<PlaylistItem>().ToHashSet();
        foreach (var item in items)
        {
            if (!selectedItems.Contains(item))
            {
                PlaylistHelper.Playlists[EditPlaylistIndex].Remove(item);
            }
        }
    }

    private void dgPlaylist_DoubleTapped(object? sender, RoutedEventArgs e)
    {
        if (dgPlaylist.SelectedItem is PlaylistItem item)
        {
            PlayItem?.Invoke(item, EventArgs.Empty);
        }
    }

    private async void ImportPlaylistFormFileButton_Click(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel?.StorageProvider == null)
        {
            return;
        }
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = false,
            FileTypeFilter = MiscUtils.ParseFileTypeFilter(Language.Language.FilterPlaylistJSON)
        });
        if (files.Count > 0)
        {
            PlaylistHelper.ReplacePlaylist(files[0].Path?.LocalPath, EditPlaylistIndex);
        }
    }
}