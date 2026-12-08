/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class PubSub {
    private final Broker broker;
    private final DeliveryMode everyMessage = new EveryMessage();
    private final DeliveryMode latestOnly = new LatestOnly();

    public PubSub(int capacity) {
        broker = new Broker(capacity);
    }

    public boolean subscribe(String subscriber, String topic) {
        return broker.subscribe(subscriber, topic, everyMessage);
    }

    public boolean subscribeLatest(String subscriber, String topic) {
        return broker.subscribe(subscriber, topic, latestOnly);
    }

    public boolean unsubscribe(String subscriber, String topic) {
        return broker.unsubscribe(subscriber, topic);
    }

    public int publish(String topic, String message) {
        return broker.publish(topic, message);
    }

    public String poll(String subscriber) {
        Message message = broker.poll(subscriber);
        return message == null ? "" : message.text();
    }

    public int pending(String subscriber) {
        return broker.pending(subscriber);
    }

    public int dropped(String subscriber) {
        return broker.dropped(subscriber);
    }
}
