import java.util.ArrayList;
import java.util.List;

/** The orders waiting for one slot, first come first served. */
class Waitlist {
    private final List<String> queue = new ArrayList<>();

    void add(String order) {
        queue.add(order);
    }

    boolean remove(String order) {
        return queue.remove(order);
    }

    String poll() {
        return queue.isEmpty() ? null : queue.remove(0);
    }

    List<String> names() {
        return new ArrayList<>(queue);
    }
}
