import java.util.List;

/** The class the tests call. It only passes calls along to the broker and the scene. */
class VehicleBus {
    private final Broker broker;
    private final SceneGraph scene = new SceneGraph();

    public VehicleBus(int capacity) {
        broker = new Broker(capacity);
    }

    public boolean subscribe(String subscriber, String topic) {
        return broker.subscribe(subscriber, topic);
    }

    public boolean unsubscribe(String subscriber, String topic) {
        return broker.unsubscribe(subscriber, topic);
    }

    public int publish(String topic, long seq, long value) {
        return broker.publish(topic, seq, value);
    }

    public String poll(String subscriber) {
        return broker.poll(subscriber);
    }

    public int pending(String subscriber) {
        return broker.pending(subscriber);
    }

    public int dropped(String subscriber) {
        return broker.dropped(subscriber);
    }

    public boolean setPriority(String subscriber, int level) {
        return broker.setPriority(subscriber, level);
    }

    public List<String> deliver(int budget) {
        return broker.deliver(budget);
    }

    public boolean updateObject(String objectId, long value, long ts) {
        return scene.update(objectId, value, ts);
    }

    public int sceneVersion() {
        return scene.version();
    }

    public int openSnapshot(String reader) {
        return scene.open(reader);
    }

    public long read(String reader, String objectId) {
        return scene.read(reader, objectId);
    }

    public long readLatest(String objectId) {
        return scene.readLatest(objectId);
    }

    public boolean closeSnapshot(String reader) {
        return scene.close(reader);
    }

    public List<String> objects(String reader) {
        return scene.listing(reader);
    }

    public boolean setLatestOnly(String subscriber, boolean enabled) {
        return broker.setLatestOnly(subscriber, enabled);
    }
}
