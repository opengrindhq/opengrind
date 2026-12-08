import java.util.List;

/** The catalog and the playlists, kept in step when a song is removed. */
class Library {
    private final Catalog catalog = new Catalog();
    private final Playlists playlists = new Playlists();

    boolean addSong(String song, String artist, String album) {
        return catalog.add(song, artist, album);
    }

    boolean hasSong(String song) {
        return catalog.has(song);
    }

    List<String> albumSongs(String album) {
        return catalog.inAlbum(album);
    }

    List<String> artistSongs(String artist) {
        return catalog.byArtist(artist);
    }

    boolean createPlaylist(String name) {
        return playlists.create(name);
    }

    boolean addToPlaylist(String name, String song) {
        return catalog.has(song) && playlists.add(name, song);
    }

    List<String> playlist(String name) {
        return playlists.songs(name);
    }

    boolean removeSong(String song) {
        if (!catalog.remove(song)) {
            return false;
        }
        playlists.forget(song);
        return true;
    }
}
