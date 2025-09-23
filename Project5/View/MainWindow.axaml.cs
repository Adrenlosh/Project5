using Avalonia.Controls;
using Avalonia.Interactivity;
using Project5.Controller;
using Project5.Controller.Helper;
using System;

namespace Project5;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Project5App.Player.PlayCompleted += Player_PlayCompleted;
        playlist.PlayItem += Playlist_PlayItem;
        DataContext = Project5App.Player;

    }

    private void Player_PlayCompleted(object? sender, EventArgs e)
    {
        NextButton_Click(sender, new());
    }

    private void Playlist_PlayItem(object? sender, EventArgs e)
    {
        if (sender is Model.PlaylistItem item)
        {
            Play(PlaylistHelper.ActivePlaylist.Items.IndexOf(item));
        }
    }

    private void PlayButton_Click(object sender, RoutedEventArgs e)
    {
        if (Project5App.Player.Status == Un4seen.Bass.BASSActive.BASS_ACTIVE_PLAYING)
        {
            Project5App.Player.Position = 0;
        }
        else
        {
            Project5App.Player.Play();
        }
    }

    private void PauseButton_Click(object sender, RoutedEventArgs e)
    {
        Project5App.Player.Pause();
    }

    private void NextButton_Click(object sender, RoutedEventArgs e)
    {
        Play(Project5App.CurrentIndex + 1);
    }

    private void PreviousButton_Click(object sender, RoutedEventArgs e)
    {
        Play(Project5App.CurrentIndex - 1);
    }

    private void StopButton_Click(object sender, RoutedEventArgs e)
    {
        Project5App.Player.Stop();
    }

    private void AddFile_Click(object sender, RoutedEventArgs e)
    {

    }

    private void AddFolder_Click(object sender, RoutedEventArgs e)
    {

    }

    private void AddURL_Click(object sender, RoutedEventArgs e)
    {

    }

    private void Play(int index)
    {
        if(index < 0 || index >= PlaylistHelper.ActivePlaylist.Items.Count)
        {
            return;
        }
        Project5App.CurrentIndex = index;
        var item = PlaylistHelper.ActivePlaylist.Items[index];
        Project5App.Player.Open(item.File);
        Project5App.Player.Play();
    }
}
