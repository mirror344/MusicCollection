public class FavoriteSong {
    public int Number { get; private set; }
    public string Note {get; set;}
    public Song? SelectedSong { get; private set; }
    public bool IsComplated { get; private set; }

    public FavoriteSong(int number, string note) {
        Number = number;

        if (string.IsNullOrWhiteSpace(note)) {
            Note = "Нет";
        }
        else {
            Note = note.Trim();
        }
    }

    public bool TryStart(Song song) {
        if (IsComplated) {
            return false;
        }
        if (SelectedSong != null) {
            return false;
        }
        if (song.IsLiked) {
            return false;
        }

        SelectedSong = song;
        return true;
    }

    public bool TryFinish() {
        if (IsComplated) {
            return false;
        }
        
        Song? song = SelectedSong;
        if (song == null) {
            return false;
        }
        if (song.IsLiked) {
            return false;
        }

        song.Liked();
        IsComplated = true;
        return true;
    }

    public string GetNote() {
        return $"{Number}) {(SelectedSong != null ? SelectedSong.Name : " ")}: {Note}";
    }
}