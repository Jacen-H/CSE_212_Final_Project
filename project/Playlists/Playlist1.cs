using System;
using System.Collections.Generic;
using Common;

namespace Playlist1;

public class Playlist1 : IPlaylist
{
    private readonly List<Song> _songs = new();
    private int _currentIndex = -1;

    public void AddSong(Song song)
    {
        if (song is null)
        {
            throw new ArgumentNullException(nameof(song));
        }

        _songs.Add(song);
    }

    public bool RemoveSong(Song song)
    {
        if (song is null || _songs.Count == 0)
        {
            return false;
        }

        int index = FindFirstMatchIndex(song);
        if (index < 0)
        {
            return false;
        }

        _songs.RemoveAt(index);

        if (_songs.Count == 0)
        {
            _currentIndex = -1;
        }
        else if (index < _currentIndex)
        {
            _currentIndex--;
        }
        else if (_currentIndex >= _songs.Count)
        {
            _currentIndex = _songs.Count - 1;
        }

        return true;
    }

    public Song? PlayNext()
    {
        if (_songs.Count == 0)
        {
            return null;
        }

        int nextIndex = _currentIndex + 1;
        if (nextIndex >= _songs.Count)
        {
            _currentIndex = _songs.Count;
            return null;
        }

        _currentIndex = nextIndex;
        return _songs[_currentIndex];
    }

    public void Reset()
    {
        _currentIndex = -1;
    }

    public bool MoveSongUp(Song song)
    {
        if (song is null || _songs.Count <= 1)
        {
            return false;
        }

        int index = FindFirstMatchIndex(song);
        if (index <= 0)
        {
            return false;
        }

        Swap(index, index - 1);
        UpdateCurrentIndexOnSwap(index, index - 1);
        return true;
    }

    public bool MoveSongDown(Song song)
    {
        if (song is null || _songs.Count <= 1)
        {
            return false;
        }

        int index = FindFirstMatchIndex(song);
        if (index < 0 || index >= _songs.Count - 1)
        {
            return false;
        }

        Swap(index, index + 1);
        UpdateCurrentIndexOnSwap(index, index + 1);
        return true;
    }

    public string ShowPlaylist()
    {
        if (_songs.Count == 0)
        {
            return "Playlist is empty.";
        }

        var lines = new List<string>(_songs.Count);
        for (int i = 0; i < _songs.Count; i++)
        {
            string marker = i == _currentIndex ? " [Current]" : string.Empty;
            lines.Add($"{i + 1}. {_songs[i]}{marker}");
        }

        return string.Join(Environment.NewLine, lines);
    }

    public int Length()
    {
        return _songs.Count;
    }

    private int FindFirstMatchIndex(Song target)
    {
        for (int i = 0; i < _songs.Count; i++)
        {
            if (AreSongsEquivalent(_songs[i], target))
            {
                return i;
            }
        }

        return -1;
    }

    private static bool AreSongsEquivalent(Song a, Song b)
    {
        return string.Equals(a.Title, b.Title, StringComparison.OrdinalIgnoreCase)
            && string.Equals(a.Artist, b.Artist, StringComparison.OrdinalIgnoreCase);
    }

    private void Swap(int indexA, int indexB)
    {
        (_songs[indexA], _songs[indexB]) = (_songs[indexB], _songs[indexA]);
    }

    private void UpdateCurrentIndexOnSwap(int indexA, int indexB)
    {
        if (_currentIndex == indexA)
        {
            _currentIndex = indexB;
        }
        else if (_currentIndex == indexB)
        {
            _currentIndex = indexA;
        }
    }
}