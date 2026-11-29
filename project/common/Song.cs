namespace Common;

public class Song
{
    public Song(string title, string artist)
    {
        Title = title;
        Artist = artist;
    }

    public string Title { get; }
    public string Artist { get; }

    public override string ToString() => $"{Title} - {Artist}";
}