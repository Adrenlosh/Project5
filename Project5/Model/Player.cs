using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Project5.Controller.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Threading;
using Un4seen.Bass;
using Un4seen.Bass.AddOn.Midi;

namespace Project5.Model
{
    public class Player : AvaloniaObject, INotifyPropertyChanged, IDisposable
    {
        public int hStream = 0;
        public int index = -1;
        public int hSoundFont = 0;
        public Dictionary<int, string> loadedPlugins = new Dictionary<int, string>();
        private Thread? notifyThread;

        public event EventHandler? PlayCompleted;

        public bool IsOpened
        {
            get
            {
                if (hStream != 0)
                {
                    return true;
                }
                return false;
            }
        }

        public BASSActive Status
        {
            get
            {
                return Bass.BASS_ChannelIsActive(hStream);
            }
        }

        public int Length
        {
            get
            {
                if (hStream != 0)
                {
                    return (int)Bass.BASS_ChannelBytes2Seconds(hStream, Bass.BASS_ChannelGetLength(hStream));
                }
                return 0;
            }
        }

        //public static readonly StyledProperty<int> PositionProperty = AvaloniaProperty.Register<Player, int>(nameof(Position), 0);
        public int Position
        {
            get
            {
                if (hStream != 0)
                {
                    return (int)Bass.BASS_ChannelBytes2Seconds(hStream, Bass.BASS_ChannelGetPosition(hStream));
                }
                return 0;
            }
            set
            {
                if (hStream != 0)
                {
                    Bass.BASS_ChannelSetPosition(hStream, Bass.BASS_ChannelSeconds2Bytes(hStream, value));
                    OnPropertyChanged(nameof(Position));
                }
            }
        }

        private Controller.Project5App.PlayMode _playMode;
        public Controller.Project5App.PlayMode PlayMode
        {
            get => _playMode;
            set
            {
                if (_playMode != value)
                {
                    _playMode = value;
                    OnPropertyChanged(nameof(PlayMode));
                }
            }
        }

        //public static readonly StyledProperty<int> VolumeProperty = AvaloniaProperty.Register<Player, int>(nameof(Volume), 80);
        public int Volume
        {
            get
            {
                return Bass.BASS_GetConfig(BASSConfig.BASS_CONFIG_GVOL_STREAM) / 100;
            }
            set
            {
                int vol = value;
                Bass.BASS_SetConfig(BASSConfig.BASS_CONFIG_GVOL_STREAM, vol * 100);
                Bass.BASS_SetConfig(BASSConfig.BASS_CONFIG_GVOL_MUSIC, vol * 100);
                OnPropertyChanged(nameof(Volume));
            }
        }

        public AudioInfo AudioInfo
        {
            get
            {
                if (hStream != 0)
                {
                    BASS_CHANNELINFO info = new BASS_CHANNELINFO();
                    Bass.BASS_ChannelGetInfo(hStream, info);
                    return new AudioInfo(info.filename);
                }
                return new AudioInfo();
            }
        }

        public Bitmap AlbumPicture
        {
            get
            {
                if (hStream != 0)
                {
                    var bmp = AudioInfoHelper.GetAudioPicture(AudioInfo.File);
                    if (bmp != null)
                        return bmp;
                }
                var bitmap = new Bitmap(AssetLoader.Open(new Uri("avares://Project5/Assets/AppIcon.ico")));
                return bitmap;
            }
        }

        public string DisplayTitle
        {
            get
            {
                if (hStream != 0)
                {
                    return AudioInfoHelper.GetDisplayTitle(AudioInfo);
                }
                return Language.Language.AppName;
            }
        }

        public Player()
        {
            BassNet.Registration("adrenloso@outlook.com", "2X39242124822");
            Bass.BASS_Init(-1, 44100, 0, IntPtr.Zero);
            loadedPlugins = Bass.BASS_PluginLoadDirectory(Path.Combine(AppContext.BaseDirectory, "Plugins"));
            SetMIDISoundFont(@"D:\Programs\音色库\ChoriumRevA.sf2");
        }

        public void Dispose()
        {
            if (hStream != 0)
            {
                Bass.BASS_StreamFree(hStream);
                hStream = 0;
            }
            if (hSoundFont != 0)
            {
                BassMidi.BASS_MIDI_FontFree(hSoundFont);
                hSoundFont = 0;
            }
            foreach (var plugin in loadedPlugins)
            {
                Bass.BASS_PluginFree(plugin.Key);
            }
            Bass.BASS_Free();
            GC.SuppressFinalize(this);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Open(string path)
        {
            if (File.Exists(path))
            {
                if (hStream != 0)
                {
                    Close();
                }
                hStream = Bass.BASS_StreamCreateFile(path, 0, 0, BASSFlag.BASS_DEFAULT);
                if (hStream == 0)
                {
                    throw new Exception("Error opening file: " + Bass.BASS_ErrorGetCode());
                }
                OnPropertyChanged(nameof(Length));
                OnPropertyChanged(nameof(AudioInfo));
                OnPropertyChanged(nameof(AlbumPicture));
                OnPropertyChanged(nameof(DisplayTitle));
                OnPropertyChanged(nameof(Status));
            }
        }

        public void Close()
        {
            if (hStream != 0)
            {
                Bass.BASS_StreamFree(hStream);
                hStream = 0;
            }
            OnPropertyChanged(nameof(Length));
            OnPropertyChanged(nameof(Position));
            OnPropertyChanged(nameof(AudioInfo));
            OnPropertyChanged(nameof(AlbumPicture));
            OnPropertyChanged(nameof(DisplayTitle));
            OnPropertyChanged(nameof(Status));
        }

        public void Play()
        {
            if (hStream != 0)
            {
                Bass.BASS_ChannelPlay(hStream, false);

                notifyThread = new Thread(() =>
                {
                    while (Status == BASSActive.BASS_ACTIVE_PLAYING)
                    {
                        OnPropertyChanged(nameof(Position));
                        OnPropertyChanged(nameof(Length));
                        Thread.Sleep(1);
                    }
                    // 播放完成时触发事件
                    if (Status == BASSActive.BASS_ACTIVE_STOPPED)
                    {
                        PlayCompleted?.Invoke(this, EventArgs.Empty);
                    }
                });
                notifyThread.IsBackground = true;
                notifyThread.Start();
                OnPropertyChanged(nameof(Length));
                OnPropertyChanged(nameof(Position));
                OnPropertyChanged(nameof(AudioInfo));
                OnPropertyChanged(nameof(Status));
            }
        }

        public void Pause()
        {
            if (hStream != 0)
            {
                Bass.BASS_ChannelPause(hStream);
                OnPropertyChanged(nameof(Length));
                OnPropertyChanged(nameof(Position));
                OnPropertyChanged(nameof(Status));
            }
        }

        public void Stop()
        {
            if (hStream != 0)
            {
                Bass.BASS_ChannelStop(hStream);
                Bass.BASS_ChannelSetPosition(hStream, 0);
                OnPropertyChanged(nameof(Length));
                OnPropertyChanged(nameof(Position));
                OnPropertyChanged(nameof(Status));
            }
        }

        public string GetAllSupportedFileFilter(string AllSupportedFileFilterString = "All Supported Files", string AllFilesString = "All Files")
        {
            return $"{Utils.BASSAddOnGetPluginFileFilter(loadedPlugins, AllSupportedFileFilterString, true)}|{AllFilesString}|*.*";
        }

        public string[] GetAllSupportedFileArray()
        {
            StringBuilder sb = new StringBuilder(Bass.SupportedStreamExtensions + ";" + Bass.SupportedMusicExtensions + ";");
            foreach (var p in loadedPlugins)
            {
                var pinfo = Bass.BASS_PluginGetInfo(p.Key);

                for (int i = 0; i < pinfo.formatc; i++)
                {
                    var f = pinfo.formats[i];
                    sb.Append(f.exts);
                    sb.Append(';');
                }
            }
            return sb.ToString().Split(';', StringSplitOptions.RemoveEmptyEntries);
        }

        public void SetMIDISoundFont(string file)
        {
            if (!File.Exists(file))
            {
                BassMidi.BASS_MIDI_FontFree(hSoundFont);
                hSoundFont = 0;
                return;
            }
            int newfont = BassMidi.BASS_MIDI_FontInit(file);
            if (newfont != 0)
            {
                BASS_MIDI_FONT[] sf = [new BASS_MIDI_FONT(newfont, -1, 0)];
                BassMidi.BASS_MIDI_StreamSetFonts(0, sf, 1);
                BassMidi.BASS_MIDI_StreamSetFonts(hStream, sf, 1);
                BassMidi.BASS_MIDI_FontFree(hSoundFont);
                hSoundFont = newfont;
            }
        }
    }
}