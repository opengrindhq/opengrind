import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class KeyValueStore {
    private final Store store = new Store();

    public KeyValueStore() {
    }

    public boolean create(String key) {
        return store.create(key);
    }

    public boolean addField(String key, String field, String kind) {
        return store.addField(key, field, kind);
    }

    public boolean writeAt(String key, String field, long position, String data) {
        Field target = store.field(key, field);
        return target != null && target.write(position, data);
    }

    public String readAt(String key, String field, long position, long count) {
        Field target = store.field(key, field);
        return target == null ? "" : target.read(position, count);
    }

    public long size(String key, String field) {
        Field target = store.field(key, field);
        return target == null ? -1 : target.size();
    }

    public long increment(String key, String field, long delta) {
        Field target = store.field(key, field);
        return target == null ? -1 : target.increment(delta);
    }

    public boolean apply(List<List<String>> ops) {
        return store.apply(ops);
    }
}
