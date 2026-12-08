import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

/** Fills a playlist from two sources in the proportion a ratio gives. */
class Mixer {
    List<String> mix(SongSource first, SongSource second, Ratio ratio, Filter rule, int count) {
        List<String> playlist = new ArrayList<>();
        Set<String> used = new HashSet<>();
        Cursor a = new Cursor(first);
        Cursor b = new Cursor(second);
        int takenA = 0;
        int takenB = 0;
        while (playlist.size() < count) {
            boolean preferA = ratio.firstIsDue(takenA, takenB);
            boolean fromA = preferA;
            Song song = preferA ? a.take(rule, used) : b.take(rule, used);
            if (song == null) {
                song = preferA ? b.take(rule, used) : a.take(rule, used);
                fromA = !preferA;
            }
            if (song == null) {
                break;
            }
            used.add(song.id);
            playlist.add(song.id);
            if (fromA) {
                takenA++;
            } else {
                takenB++;
            }
        }
        return playlist;
    }
}
