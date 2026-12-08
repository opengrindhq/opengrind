import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Named lists of song ids, each in the order songs were added. */
class Playlists {
    private final Map<String, List<String>> lists = new LinkedHashMap<>();

    boolean create(String name) {
        if (name.isEmpty() || lists.containsKey(name)) {
            return false;
        }
        lists.put(name, new ArrayList<>());
        return true;
    }

    boolean add(String name, String songId) {
        List<String> songs = lists.get(name);
        if (songs == null || songs.contains(songId)) {
            return false;
        }
        songs.add(songId);
        return true;
    }

    List<String> songs(String name) {
        List<String> songs = lists.get(name);
        return songs == null ? new ArrayList<>() : new ArrayList<>(songs);
    }

    void forget(String songId) {
        for (List<String> songs : lists.values()) {
            songs.remove(songId);
        }
    }
}
