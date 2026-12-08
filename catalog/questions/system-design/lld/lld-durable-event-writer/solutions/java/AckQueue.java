import java.util.ArrayList;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** The callers waiting for their event to become durable, and the acknowledgements ready to be taken. */
class AckQueue {
    private final Map<Long, String> waiting = new LinkedHashMap<>();
    private final List<String> ready = new ArrayList<>();

    void waitFor(String thread, long seq) {
        if (!thread.isEmpty()) waiting.put(seq, thread);
    }

    void release(long upTo) {
        Iterator<Map.Entry<Long, String>> it = waiting.entrySet().iterator();
        while (it.hasNext()) {
            Map.Entry<Long, String> entry = it.next();
            if (entry.getKey() <= upTo) {
                ready.add(entry.getValue() + ":" + entry.getKey());
                it.remove();
            }
        }
    }

    List<String> take() {
        List<String> taken = new ArrayList<>(ready);
        ready.clear();
        return taken;
    }

    void drop() {
        waiting.clear();
    }
}
