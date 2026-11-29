using Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PlaylistTests;

[TestClass]
public class Playlist1FunctionalTests
{
    private static IPlaylist CreatePlaylist() => new Playlist1.Playlist1();

    [TestMethod]
    public void PlayNext_EmptyPlaylist_ReturnsNull()
    {
        var playlist = CreatePlaylist();
        Assert.IsNull(playlist.PlayNext());
    }

    [TestMethod]
    public void Reset_EmptyPlaylist_DoesNotThrowAndKeepsLengthZero()
    {
        var playlist = CreatePlaylist();
        playlist.Reset();
        Assert.AreEqual(0, playlist.Length());
        Assert.IsNull(playlist.PlayNext());
    }

    [TestMethod]
    public void RemoveSong_SongNotFound_ReturnsFalseAndPreservesPlaylist()
    {
        var playlist = CreatePlaylist();
        playlist.AddSong(new Song("Song A", "Artist 1"));

        bool removed = playlist.RemoveSong(new Song("Missing", "Nobody"));

        Assert.IsFalse(removed);
        Assert.AreEqual(1, playlist.Length());
    }

    [TestMethod]
    public void MoveSongUp_AlreadyFirst_ReturnsFalse()
    {
        var playlist = CreatePlaylist();
        var s1 = new Song("Song A", "Artist 1");
        var s2 = new Song("Song B", "Artist 2");
        playlist.AddSong(s1);
        playlist.AddSong(s2);

        Assert.IsFalse(playlist.MoveSongUp(s1));
        Assert.AreEqual(s1, playlist.PlayNext());
    }

    [TestMethod]
    public void MoveSongDown_AlreadyLast_ReturnsFalse()
    {
        var playlist = CreatePlaylist();
        var s1 = new Song("Song A", "Artist 1");
        var s2 = new Song("Song B", "Artist 2");
        playlist.AddSong(s1);
        playlist.AddSong(s2);

        Assert.IsFalse(playlist.MoveSongDown(s2));
    }

    [TestMethod]
    public void MoveSongUpAndDown_SongNotFound_ReturnsFalse()
    {
        var playlist = CreatePlaylist();
        playlist.AddSong(new Song("Song A", "Artist 1"));

        var missing = new Song("Ghost Track", "Unknown");
        Assert.IsFalse(playlist.MoveSongUp(missing));
        Assert.IsFalse(playlist.MoveSongDown(missing));
    }

    [TestMethod]
    public void PlayNext_AfterFinalSong_ReturnsNullUntilReset()
    {
        var playlist = CreatePlaylist();
        var s1 = new Song("Song A", "Artist 1");
        var s2 = new Song("Song B", "Artist 2");
        playlist.AddSong(s1);
        playlist.AddSong(s2);

        Assert.AreEqual(s1, playlist.PlayNext());
        Assert.AreEqual(s2, playlist.PlayNext());
        Assert.IsNull(playlist.PlayNext());

        playlist.Reset();
        Assert.AreEqual(s1, playlist.PlayNext());
    }

    [TestMethod]
    public void DuplicateSongs_AllowedAndOperationsTargetFirstMatch()
    {
        var playlist = CreatePlaylist();
        var dupA = new Song("Repeat", "Band X");
        var otherB = new Song("Middle", "Band Y");
        var dupA2 = new Song("Repeat", "Band X");

        playlist.AddSong(dupA);
        playlist.AddSong(otherB);
        playlist.AddSong(dupA2);

        Assert.AreEqual(3, playlist.Length());
        Assert.IsTrue(playlist.MoveSongDown(dupA));
        Assert.AreEqual(otherB, playlist.PlayNext());
        Assert.AreEqual(dupA, playlist.PlayNext());

        playlist.Reset();
        Assert.IsTrue(playlist.RemoveSong(new Song("Repeat", "Band X")));
        Assert.AreEqual(2, playlist.Length());
    }
}