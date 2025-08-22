using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Project5.View.UserControls;

public partial class LyricsView : UserControl
{
    // 1. 将字段声明为可空类型，并在使用前进行空检查
    private TextBlock? _lyricsTextBlock;
    private TextBlock? _highlightedWord;
    private List<(TimeSpan Time, string Word)> _timedWords = [];

    public static readonly StyledProperty<Color> HighlightColorProperty =
        AvaloniaProperty.Register<LyricsView, Color>(
            nameof(HighlightColor), default);

    public static readonly StyledProperty<Color> NormalColorProperty =
        AvaloniaProperty.Register<LyricsView, Color>(
            nameof(NormalColor), Colors.Black);

    public static readonly StyledProperty<int> LineCountProperty =
        AvaloniaProperty.Register<LyricsView, int>(
            nameof(LineCount), 1);

    public Color HighlightColor
    {
        get => GetValue(HighlightColorProperty);
        set => SetValue(HighlightColorProperty, value);
    }

    public Color NormalColor
    {
        get => GetValue(NormalColorProperty);
        set => SetValue(NormalColorProperty, value);
    }

    public int LineCount
    {
        get => GetValue(LineCountProperty);
        set => SetValue(LineCountProperty, value);
    }

    public LyricsView()
    {
        InitializeComponent();
    }

    // 2. 修改 InitializeComponent 方法，确保安全赋值和使用
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);

        _lyricsTextBlock = this.FindControl<TextBlock>("LyricsTextBlock");
        _highlightedWord = this.FindControl<TextBlock>("HighlightedWord");

        // Set initial colors based on properties
        if (_highlightedWord != null)
        {
            _highlightedWord.Foreground = new SolidColorBrush(HighlightColor);
        }
    }

    public void LoadLrc(string lrcContent)
    {
        var lines = Regex.Split(lrcContent, "\r\n|\r|\n");

        foreach (var line in lines)
        {
            if (line.StartsWith("["))
            {
                // Standard LRC format
                var timeMatch = Regex.Match(line, @"$(\d+:\d+\.\d+)$(.*)");
                if (timeMatch.Success)
                {
                    var timeSpan = TimeSpan.ParseExact(timeMatch.Groups[1].Value, "mm\\:ss\\.ff", null);
                    _timedWords.Add((timeSpan, timeMatch.Groups[2].Value.Trim()));
                }
            }
            else
            {
                // Word-by-word LRC format
                var wordMatches = Regex.Matches(line, @"<(\d+:\d+\.\d+)>(.*?)");
                foreach (Match wordMatch in wordMatches)
                {
                    var timeSpan = TimeSpan.ParseExact(wordMatch.Groups[1].Value, "mm\\:ss\\.ff", null);
                    _timedWords.Add((timeSpan, wordMatch.Groups[2].Value.Trim()));
                }
            }
        }

        // Sort words by their timestamp
        _timedWords.Sort((x, y) => x.Time.CompareTo(y.Time));
    }

    public void RollToTime(TimeSpan currentTime)
    {
        var lines = GetLines(currentTime);
        string lyricsText = "";

        foreach (var line in lines)
        {
            if (!string.IsNullOrEmpty(line))
            {
                lyricsText += $"{line}\n";
            }
        }

        _lyricsTextBlock.Text = lyricsText;

        // Highlight the word corresponding to the current time
        var highlightedWord = string.Empty;
        foreach (var timedWord in _timedWords)
        {
            if (currentTime >= timedWord.Time && highlightedWord == "")
            {
                highlightedWord = timedWord.Word;
            }
        }

        _highlightedWord.Text = highlightedWord;
    }

    private List<string> GetLines(TimeSpan currentTime)
    {
        var lines = new List<string>();
        int lineIndex = 0;

        foreach (var timedWord in _timedWords)
        {
            if (currentTime >= timedWord.Time && string.IsNullOrEmpty(lines[lineIndex]))
            {
                lines.Add(timedWord.Word);
            }
            else
            {
                // Handle the previous and next lines based on LineCount property
                int startLine = Math.Max(0, lineIndex - LineCount / 2);
                int endLine = Math.Min(_timedWords.Count, lineIndex + (LineCount % 2 == 0 ? LineCount / 2 : LineCount / 2 + 1));

                for (int i = startLine; i < endLine; i++)
                {
                    lines[i] = _timedWords[i].Word;
                }
            }

            lineIndex++;
        }

        return lines;
    }
}