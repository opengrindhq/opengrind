import java.util.HashMap;
import java.util.Map;

/** Keeps the topics and every subscriber's mailbox, and routes each message. */
class Broker {
    private final int capacity;
    private final Map<String, Topic> topics = new HashMap<>();
    private final Map<String, Mailbox> mailboxes = new HashMap<>();

    Broker(int capacity) {
        this.capacity = Math.max(1, capacity);
    }

    boolean subscribe(String subscriber, String topic, DeliveryMode mode) {
        if (subscriber.isEmpty() || topic.isEmpty()) return false;
        Topic found = topics.computeIfAbsent(topic, name -> new Topic(name));
        Mailbox box = mailboxes.computeIfAbsent(subscriber, name -> new Mailbox(capacity));
        return found.add(subscriber, box, mode);
    }

    boolean unsubscribe(String subscriber, String topic) {
        Topic found = topics.get(topic);
        return found != null && found.remove(subscriber);
    }

    int publish(String topic, String body) {
        Topic found = topics.get(topic);
        return found == null ? 0 : found.publish(body);
    }

    Message poll(String subscriber) {
        Mailbox box = mailboxes.get(subscriber);
        return box == null ? null : box.take();
    }

    int pending(String subscriber) {
        Mailbox box = mailboxes.get(subscriber);
        return box == null ? 0 : box.size();
    }

    int dropped(String subscriber) {
        Mailbox box = mailboxes.get(subscriber);
        return box == null ? 0 : box.dropped;
    }
}
