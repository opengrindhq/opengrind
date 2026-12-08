import java.util.List;
import java.util.Set;

/** Reads one source from the front, for one playlist only. */
class Cursor {
    private final List<Song> songs;
    private int position = 0;

    Cursor(SongSource source) {
        this.songs = source.songs();
    }

    /** The next song the rule allows that is not used yet, or null. Songs passed over are gone for this playlist. */
    Song take(Filter rule, Set<String> used) {
        while (position < songs.size()) {
            Song song = songs.get(position++);
            if (rule.allows(song) && !used.contains(song.id)) {
                return song;
            }
        }
        return null;
    }
}
