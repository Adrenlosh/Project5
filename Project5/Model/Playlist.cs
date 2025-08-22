using Avalonia;
using Project5.Controller.Helper;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Project5.Model
{
    public class Playlist : AvaloniaObject, INotifyPropertyChanged
    {
        public string Name { get; set; }

        private AddRangeAbleObservableCollection<PlaylistItem> _items = new AddRangeAbleObservableCollection<PlaylistItem>();
        public AddRangeAbleObservableCollection<PlaylistItem> Items
        {
            get => _items;
            set
            {
                _items = value;
                OnPropertyChanged(nameof(Count));
                OnPropertyChanged(nameof(TotalLength));
            }
        }

        public bool IsActive { get; set; } = false;

        public long TotalLength
        {
            get => _items.Sum(x => x.Length);
        }

        public int Count
        {
            get => _items.Count;
        }

        public Playlist(string name = "")
        {
            Name = name;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public int Add(PlaylistItem item)
        {
            Items.Add(item);
            OnPropertyChanged(nameof(Count));
            OnPropertyChanged(nameof(TotalLength));
            return Count - 1;
        }

        public int Add(string file)
        {
            PlaylistItem item = new PlaylistItem();
            AudioInfo audioInfo = AudioInfoHelper.GetAudioInfo(file);
            item.File = file;
            item.DisplayTitle = AudioInfoHelper.GetDisplayTitle(audioInfo);
            item.Length = audioInfo.Length;
            _items.Add(item);
            OnPropertyChanged(nameof(Count));
            OnPropertyChanged(nameof(TotalLength));
            return Count - 1;
        }

        public void AddRange(IEnumerable<PlaylistItem> items)
        {
            _items.AddRange(items);
            OnPropertyChanged(nameof(Count));
            OnPropertyChanged(nameof(TotalLength));
        }

        public void Remove(int index)
        {
            string file = _items[index].File;
            OnPropertyChanged(nameof(Count));
            OnPropertyChanged(nameof(TotalLength));
            _items.RemoveAt(index);
        }

        public void Remove(PlaylistItem item)
        {
            _items.Remove(item);
            OnPropertyChanged(nameof(Count));
            OnPropertyChanged(nameof(TotalLength));
        }

        public void Clear()
        {
            _items.Clear();
            OnPropertyChanged(nameof(Count));
            OnPropertyChanged(nameof(TotalLength));
        }

        public bool IsOutOfRange(int index)
        {
            return !(index >= 0 && index < _items.Count);
        }
    }
}