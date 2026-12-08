import java.util.ArrayList;
import java.util.List;

/** The stretches of the board the game shows: the top, and the players around one player. */
final class Window {
    private Window() {}

    /** The first k entries of order as text, or all of them when there are fewer. */
    static List<String> first(List<Entry> order, int k) {
        if (k <= 0) return new ArrayList<>();
        return shown(order.subList(0, Math.min(k, order.size())));
    }

    /** The entries from distance places above index to distance places below it, cut at the ends. */
    static List<String> around(List<Entry> order, int index, int distance) {
        if (distance < 0) return new ArrayList<>();
        int start = Math.max(0, index - distance);
        return shown(order.subList(start, Math.min(order.size(), index + distance + 1)));
    }

    /** Page number of the board, counting from 1, size entries to a page; empty past the end. */
    static List<String> page(List<Entry> order, int number, int size) {
        if (number < 1 || size < 1) return new ArrayList<>();
        long start = (long) (number - 1) * size;
        if (start >= order.size()) return new ArrayList<>();
        return shown(order.subList((int) start, (int) Math.min(order.size(), start + size)));
    }

    private static List<String> shown(List<Entry> entries) {
        List<String> out = new ArrayList<>(entries.size());
        for (Entry entry : entries) out.add(entry.show());
        return out;
    }
}
