import java.util.LinkedHashMap;
import java.util.Map;

/** A named topic and the subscriptions that follow it now, in the order they came. */
class Topic {
    final String name;
    private final Map<String, Subscription> subscriptions = new LinkedHashMap<>();

    Topic(String name) {
        this.name = name;
    }

    boolean add(String subscriber, Mailbox mailbox, DeliveryMode mode) {
        if (subscriptions.containsKey(subscriber)) return false;
        subscriptions.put(subscriber, new Subscription(mailbox, mode));
        return true;
    }

    boolean remove(String subscriber) {
        Subscription subscription = subscriptions.remove(subscriber);
        if (subscription == null) return false;
        subscription.mailbox.removeTopic(name);
        return true;
    }

    int publish(String body) {
        Message message = new Message(name, body);
        for (Subscription subscription : subscriptions.values()) {
            subscription.deliver(message);
        }
        return subscriptions.size();
    }
}
