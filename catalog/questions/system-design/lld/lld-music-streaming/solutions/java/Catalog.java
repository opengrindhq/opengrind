import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** The songs on offer, kept in the order they were added. */
class Catalog {
    private final Map<String, Song> songs = new LinkedHashMap<>();

    boolean add(String id, String artist, String album) {
        if (id.isEmpty() || artist.isEmpty() || album.isEmpty() || songs.containsKey(id)) {
            return false;
        }
        songs.put(id, new Song(id, artist, album));
        return true;
    }

    boolean has(String id) {
        return songs.containsKey(id);
    }

    boolean remove(String id) {
        return songs.remove(id) != null;
    }

    List<String> inAlbum(String album) {
        List<String> ids = new ArrayList<>();
        for (Song song : songs.values()) {
            if (song.album.equals(album)) {
                ids.add(song.id);
            }
        }
        return ids;
    }

    List<String> byArtist(String artist) {
        List<String> ids = new ArrayList<>();
        for (Song song : songs.values()) {
            if (song.artist.equals(artist)) {
                ids.add(song.id);
            }
        }
        return ids;
    }
}
