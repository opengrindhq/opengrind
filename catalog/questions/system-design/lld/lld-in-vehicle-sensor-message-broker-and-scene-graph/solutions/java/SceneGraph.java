import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.TreeMap;

/** Swaps in a new snapshot for each applied update, and keeps the one each reader pinned. */
class SceneGraph {
    private Snapshot current = new Snapshot(0, new TreeMap<>(), new TreeMap<>());
    private final Map<String, Snapshot> pinned = new HashMap<>();

    boolean update(String objectId, long value, long ts) {
        if (objectId.isEmpty() || value < 0 || ts < 0) return false;
        Long held = current.stamps.get(objectId);
        if (held != null && ts <= held) return false;
        current = current.withObject(objectId, value, ts);
        return true;
    }

    int version() {
        return current.version;
    }

    int open(String reader) {
        if (reader.isEmpty() || pinned.containsKey(reader)) return -1;
        pinned.put(reader, current);
        return current.version;
    }

    long read(String reader, String objectId) {
        Snapshot snapshot = pinned.get(reader);
        return snapshot == null ? -1 : snapshot.valueOf(objectId);
    }

    long readLatest(String objectId) {
        return current.valueOf(objectId);
    }

    boolean close(String reader) {
        return pinned.remove(reader) != null;
    }

    List<String> listing(String reader) {
        Snapshot snapshot = pinned.get(reader);
        return snapshot == null ? new ArrayList<>() : snapshot.listing();
    }
}
