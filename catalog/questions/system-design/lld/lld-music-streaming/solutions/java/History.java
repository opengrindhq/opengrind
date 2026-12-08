import java.util.ArrayList;
import java.util.List;

/** Every song that has started, oldest first. */
class History {
    private final List<String> plays = new ArrayList<>();

    void record(String song) {
        plays.add(song);
    }

    List<String> entries() {
        return new ArrayList<>(plays);
    }
}
