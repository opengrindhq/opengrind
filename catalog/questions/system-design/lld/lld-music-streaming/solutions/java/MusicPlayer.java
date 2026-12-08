import java.util.List;

/** The class the tests call. It only passes calls along and turns nothing into each method's answer. */
class MusicPlayer {
    private final Library library = new Library();
    private final Player player = new Player(library);

    public MusicPlayer() {
    }

    public boolean addSong(String song, String artist, String album) {
        return library.addSong(song, artist, album);
    }

    public boolean enqueue(String song) {
        return player.enqueue(song);
    }

    public String playNext() {
        return orEmpty(player.playNext());
    }

    public String current() {
        return orEmpty(player.current());
    }

    public List<String> upcoming() {
        return player.upcoming();
    }

    public List<String> history() {
        return player.history();
    }

    public List<String> albumSongs(String album) {
        return library.albumSongs(album);
    }

    public List<String> artistSongs(String artist) {
        return library.artistSongs(artist);
    }

    public boolean createPlaylist(String name) {
        return library.createPlaylist(name);
    }

    public boolean addToPlaylist(String name, String song) {
        return library.addToPlaylist(name, song);
    }

    public List<String> playlist(String name) {
        return library.playlist(name);
    }

    public int enqueuePlaylist(String name) {
        return player.enqueuePlaylist(name);
    }

    public boolean removeSong(String song) {
        return library.removeSong(song);
    }

    public boolean moveUpcoming(int fromPos, int toPos) {
        return player.move(fromPos, toPos);
    }

    public boolean removeUpcoming(int pos) {
        return player.removeUpcoming(pos);
    }

    public boolean shuffleUpcoming(int seed) {
        return player.shuffleUpcoming(seed);
    }

    public boolean setRepeat(String mode) {
        return player.setRepeat(mode);
    }

    public String songFinished() {
        return orEmpty(player.songFinished());
    }

    private static String orEmpty(String song) {
        return song == null ? "" : song;
    }
}
