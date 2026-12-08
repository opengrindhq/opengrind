import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

/** A list of songs kept in the order they were added. */
class ListSource implements SongSource {
    private final List<Song> items = new ArrayList<>();
    private final Set<String> ids = new HashSet<>();

    boolean add(Song song) {
        if (song.id.isEmpty() || !ids.add(song.id)) {
            return false;
        }
        items.add(song);
        return true;
    }

    @Override
    public List<Song> songs() {
        return items;
    }
}
