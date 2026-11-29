namespace Common;

public interface IPlaylist
{
    void AddSong(Song song);
    bool RemoveSong(Song song);
    Song? PlayNext();
    void Reset();
    bool MoveSongUp(Song song);
    bool MoveSongDown(Song song);
    string ShowPlaylist();
    int Length();
}