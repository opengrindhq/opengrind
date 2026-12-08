import java.util.ArrayList;
import java.util.List;

/** A list of song ids and the place in it that is playing now. */
class PlayQueue {
    private final List<String> items = new ArrayList<>();
    int position = -1;

    void add(String song) {
        items.add(song);
    }

    int size() {
        return items.size();
    }

    String current() {
        return position < 0 ? null : items.get(position);
    }

    void moveTo(int index) {
        position = index;
    }

    List<String> upcoming() {
        return new ArrayList<>(items.subList(position + 1, items.size()));
    }

    boolean move(int fromPos, int toPos) {
        int count = items.size() - position - 1;
        if (fromPos < 0 || fromPos >= count || toPos < 0 || toPos >= count) {
            return false;
        }
        int base = position + 1;
        String song = items.remove(base + fromPos);
        items.add(base + toPos, song);
        return true;
    }

    boolean removeUpcoming(int pos) {
        int count = items.size() - position - 1;
        if (pos < 0 || pos >= count) {
            return false;
        }
        items.remove(position + 1 + pos);
        return true;
    }

    void replaceUpcoming(List<String> songs) {
        items.subList(position + 1, items.size()).clear();
        items.addAll(songs);
    }
}
