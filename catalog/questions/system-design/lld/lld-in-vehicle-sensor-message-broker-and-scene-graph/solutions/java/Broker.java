import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Owns the subscribers and the last sequence number of each topic, so stale readings stop here. */
class Broker {
    private final int capacity;
    private final Map<String, Long> lastSeq = new HashMap<>();
    /** In the order they first subscribed, which breaks ties in deliver. */
    private final Map<String, Subscriber> subscribers = new LinkedHashMap<>();

    Broker(int capacity) {
        this.capacity = Math.max(1, capacity);
    }

    boolean subscribe(String name, String topic) {
        if (name.isEmpty() || topic.isEmpty()) return false;
        Subscriber sub = subscribers.get(name);
        if (sub == null) {
            sub = new Subscriber(name, capacity);
            subscribers.put(name, sub);
        }
        return sub.topics.add(topic);
    }

    boolean unsubscribe(String name, String topic) {
        Subscriber sub = subscribers.get(name);
        return sub != null && sub.topics.remove(topic);
    }

    int publish(String topic, long seq, long value) {
        if (topic.isEmpty() || seq <= lastSeq.getOrDefault(topic, 0L)) return -1;
        lastSeq.put(topic, seq);
        Message message = new Message(topic, seq, value);
        int reached = 0;
        for (Subscriber sub : subscribers.values()) {
            if (sub.topics.contains(topic)) {
                sub.offer(message);
                reached++;
            }
        }
        return reached;
    }

    String poll(String name) {
        Subscriber sub = subscribers.get(name);
        Message message = sub == null ? null : sub.take();
        return message == null ? "" : message.text();
    }

    int pending(String name) {
        Subscriber sub = subscribers.get(name);
        return sub == null ? 0 : sub.pending();
    }

    int dropped(String name) {
        Subscriber sub = subscribers.get(name);
        return sub == null ? 0 : sub.dropped;
    }

    boolean setPriority(String name, int level) {
        Subscriber sub = subscribers.get(name);
        if (sub == null) return false;
        sub.priority = level;
        return true;
    }

    boolean setLatestOnly(String name, boolean enabled) {
        Subscriber sub = subscribers.get(name);
        if (sub == null) return false;
        sub.latestOnly = enabled;
        return true;
    }

    List<String> deliver(int budget) {
        List<String> out = new ArrayList<>();
        for (int i = 0; i < budget; i++) {
            Subscriber best = null;
            for (Subscriber sub : subscribers.values()) {
                if (sub.pending() > 0 && (best == null || sub.priority > best.priority)) {
                    best = sub;
                }
            }
            if (best == null) break;
            out.add(best.name + " " + best.take().text());
        }
        return out;
    }
}
