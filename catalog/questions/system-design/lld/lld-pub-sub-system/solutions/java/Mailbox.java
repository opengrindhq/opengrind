import java.util.ArrayDeque;
import java.util.Deque;
import java.util.Iterator;

/** One subscriber's bounded queue. A full mailbox drops its oldest message, so a publisher never waits. */
class Mailbox {
    final int capacity;
    final Deque<Message> waiting = new ArrayDeque<>();
    int dropped = 0;

    Mailbox(int capacity) {
        this.capacity = capacity;
    }

    void offer(Message message) {
        if (waiting.size() >= capacity) {
            waiting.pollFirst();
            dropped++;
        }
        waiting.addLast(message);
    }

    void replace(Message message) {
        Iterator<Message> it = waiting.iterator();
        while (it.hasNext()) {
            if (it.next().topic.equals(message.topic)) {
                it.remove();
                waiting.addLast(message);
                return;
            }
        }
        offer(message);
    }

    Message take() {
        return waiting.pollFirst();
    }

    void removeTopic(String topic) {
        waiting.removeIf(m -> m.topic.equals(topic));
    }

    int size() {
        return waiting.size();
    }
}
