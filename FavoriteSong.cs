public class FavoriteSong {
    public int Number { get; private set; }
    public string Note {get; set;}
    public Song? SelectedSong { get; private set; }
    public FavoriteSongStatus Status { get; private set; }

    public FavoriteSong(int number, string note) {
        Number = number;

        if (string.IsNullOrWhiteSpace(note)) {
            Note = "Нет";
        }
        else {
            Note = note.Trim();
        }

        SelectedSong = null;
        Status = FavoriteSongStatus.NotLiked;
    }

    public bool TryStart(Song song) {
        if (Status != FavoriteSongStatus.NotLiked) {
            return false;
        }

        SelectedSong = song;
        Status = FavoriteSongStatus.Selected;
        return true;
    }

    public bool TryFinish() {
        if (Status == FavoriteSongStatus.Selected) {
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
        Status = FavoriteSongStatus.Liked;
        return true;
    }

    public bool TryDelete() {
        if (Status != FavoriteSongStatus.NotLiked && Status != FavoriteSongStatus.Selected) {
            return false;
        }

        Status = FavoriteSongStatus.Deleted;
        return true;
    }

    public string GetNote() {
        return $"{Number}) {(SelectedSong != null ? SelectedSong.Name : " ")}: {Note}";
    }
}