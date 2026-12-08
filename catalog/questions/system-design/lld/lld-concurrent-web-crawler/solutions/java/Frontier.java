import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;

/** The shared state: pages claimed, the queue still to fetch, and who is fetching what, all behind one lock. */
class Frontier {
    static final String WAIT = "wait";
    static final String DONE = "done";

    private final Object lock = new Object();
    private final Set<String> visited = new HashSet<>();
    private final ArrayDeque<String> queue = new ArrayDeque<>();
    private final Map<Integer, String> inFlight = new HashMap<>();

    /** Adds the page and queues it, in one step, unless it was claimed before. */
    boolean claim(String url) {
        synchronized (lock) {
            if (!visited.add(url)) return false;
            queue.addLast(url);
            return true;
        }
    }

    /** The next page for this worker, or wait or done when the queue is empty. */
    String take(int worker) {
        synchronized (lock) {
            if (inFlight.containsKey(worker)) return "";
            if (!queue.isEmpty()) {
                String url = queue.pollFirst();
                inFlight.put(worker, url);
                return url;
            }
            return inFlight.isEmpty() ? DONE : WAIT;
        }
    }

    String current(int worker) {
        synchronized (lock) {
            return inFlight.getOrDefault(worker, "");
        }
    }

    void release(int worker) {
        synchronized (lock) {
            inFlight.remove(worker);
        }
    }

    boolean busy(int worker) {
        synchronized (lock) {
            return inFlight.containsKey(worker);
        }
    }

    int pending() {
        synchronized (lock) {
            return queue.size() + inFlight.size();
        }
    }

    List<String> visitedSorted() {
        synchronized (lock) {
            List<String> out = new ArrayList<>(visited);
            Collections.sort(out);
            return out;
        }
    }
}
