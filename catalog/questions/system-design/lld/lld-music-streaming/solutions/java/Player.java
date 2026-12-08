import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** What is queued, what has played, and how playback moves on. */
class Player {
    private final Library library;
    private final PlayQueue queue = new PlayQueue();
    private final History log = new History();
    private final Shuffler shuffler = new Shuffler();
    private final Map<String, PlaybackMode> modes = new LinkedHashMap<>();
    private PlaybackMode mode;

    Player(Library library) {
        this.library = library;
        PlaybackMode off = new Linear();
        modes.put("off", off);
        modes.put("one", new RepeatOne(off));
        modes.put("all", new RepeatAll());
        mode = off;
    }

    boolean enqueue(String song) {
        if (!library.hasSong(song)) {
            return false;
        }
        queue.add(song);
        return true;
    }

    int enqueuePlaylist(String name) {
        List<String> songs = library.playlist(name);
        for (String song : songs) {
            queue.add(song);
        }
        return songs.size();
    }

    String playNext() {
        return play(false);
    }

    String songFinished() {
        return play(true);
    }

    private String play(boolean ended) {
        int index = mode.next(queue.position, queue.size(), ended);
        if (index < 0) {
            return null;
        }
        queue.moveTo(index);
        String song = queue.current();
        log.record(song);
        return song;
    }

    String current() {
        return queue.current();
    }

    List<String> upcoming() {
        return queue.upcoming();
    }

    List<String> history() {
        return log.entries();
    }

    boolean move(int fromPos, int toPos) {
        return queue.move(fromPos, toPos);
    }

    boolean removeUpcoming(int pos) {
        return queue.removeUpcoming(pos);
    }

    boolean shuffleUpcoming(int seed) {
        if (seed < 0) {
            return false;
        }
        queue.replaceUpcoming(shuffler.shuffle(queue.upcoming(), seed));
        return true;
    }

    boolean setRepeat(String name) {
        PlaybackMode chosen = modes.get(name);
        if (chosen == null) {
            return false;
        }
        mode = chosen;
        return true;
    }
}
