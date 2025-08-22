using Microsoft.Extensions.Configuration;
using Project5.Configuration;
using Project5.Controller.Helper;
using Project5.Model;
using System.ComponentModel;

namespace Project5.Controller
{
    public static class Project5App
    {
        public static Player Player = new Player();
        public static IConfiguration? Configuration { get; set; } = null;
        public static int CurrentIndex { get; set; } = -1;

        public enum PlayMode
        {
            OrderPlay,
            PlaylistLoop,
            TrackLoop,
            ShufflePlay
        }

        public enum ABRepeatMode
        {
            None = 0,
            ASelected = 1,
            ABRepeat = 2
        };

        public class FileSearchArgs
        {
            public string Directory { get; set; } = string.Empty;

            public bool SearchSubDir { get; set; } = true;

            public FileSearchArgs(string dir, bool searchSubDir) { Directory = dir; SearchSubDir = searchSubDir; }
        }

        public class MediaLibraryDirectory
        {
            public string Directory { get; set; } = string.Empty;


            public MediaLibraryDirectory(string dir) { Directory = dir; }

            public MediaLibraryDirectory() { }
        }

        public static void Initialize()
        {
            LoadConfig();
            MediaLibraryHelper.LoadMediaLibrary();
            PlaylistHelper.LoadPlaylists();
            PlayHistoryHelper.LoadHistory();
        }

        public static void Shutdown()
        {
            SaveConfig();
            MediaLibraryHelper.SaveMediaLibrary();
            PlayHistoryHelper.SaveHistory();
            PlaylistHelper.SavePlaylists();
        }

        private static void SaveConfig()
        {
            var playerConfig = new PlayerConfig
            {
                Volume = Player.Volume,
                PlayMode = (int)Player.PlayMode
            };
            AppConfigManager.SaveConfiguration(new { PlayerConfig = playerConfig });
        }

        private static void LoadConfig()
        {
            Configuration = AppConfigManager.BuildConfiguration();
            Player.Volume = Configuration.GetValue<int>("PlayerConfig:Volume");
            Player.PlayMode = (PlayMode)Configuration.GetValue<int>("PlayerConfig:PlayMode");
        }
    }
}