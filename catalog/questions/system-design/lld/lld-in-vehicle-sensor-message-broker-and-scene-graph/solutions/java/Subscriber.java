import java.util.ArrayDeque;
import java.util.Deque;
import java.util.HashSet;
import java.util.Iterator;
import java.util.Set;

/** A name, its topics and its own bounded queue, which decides how a new reading enters. */
class Subscriber {
    final String name;
    final int capacity;
    int priority = 0;
    boolean latestOnly = false;
    int dropped = 0;
    final Set<String> topics = new HashSet<>();
    private final Deque<Message> queue = new ArrayDeque<>();

    Subscriber(String name, int capacity) {
        this.name = name;
        this.capacity = capacity;
    }

    void offer(Message message) {
        if (latestOnly) {
            Iterator<Message> it = queue.iterator();
            while (it.hasNext()) {
                if (it.next().topic.equals(message.topic)) {
                    it.remove();
                    dropped++;
                }
            }
        }
        if (queue.size() >= capacity) {
            queue.pollFirst();
            dropped++;
        }
        queue.addLast(message);
    }

    Message take() {
        return queue.pollFirst();
    }

    int pending() {
        return queue.size();
    }
}
