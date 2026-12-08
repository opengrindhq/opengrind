import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.TreeMap;

/** One version of the scene. It is never changed once made. */
class Snapshot {
    final int version;
    final Map<String, Long> values;
    final Map<String, Long> stamps;

    Snapshot(int version, Map<String, Long> values, Map<String, Long> stamps) {
        this.version = version;
        this.values = values;
        this.stamps = stamps;
    }

    Snapshot withObject(String objectId, long value, long ts) {
        Map<String, Long> newValues = new TreeMap<>(values);
        Map<String, Long> newStamps = new TreeMap<>(stamps);
        newValues.put(objectId, value);
        newStamps.put(objectId, ts);
        return new Snapshot(version + 1, newValues, newStamps);
    }

    long valueOf(String objectId) {
        return values.getOrDefault(objectId, -1L);
    }

    List<String> listing() {
        List<String> out = new ArrayList<>();
        for (Map.Entry<String, Long> entry : new TreeMap<>(values).entrySet()) {
            out.add(entry.getKey() + "=" + entry.getValue());
        }
        return out;
    }
}
