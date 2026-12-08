import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** One insertion-ordered group of entries for each count, so the oldest use in a group is first. */
class LfuPolicy implements EvictionPolicy {
    private final Map<Integer, LinkedHashMap<String, Entry>> groups = new HashMap<>();
    private int lowest = 0;

    @Override
    public void added(Entry entry) {
        groups.computeIfAbsent(entry.frequency, f -> new LinkedHashMap<>()).put(entry.key, entry);
        lowest = entry.frequency;
    }

    @Override
    public void used(Entry entry) {
        int old = entry.frequency;
        takeOut(entry);
        entry.frequency++;
        groups.computeIfAbsent(entry.frequency, f -> new LinkedHashMap<>()).put(entry.key, entry);
        if (old == lowest && !groups.containsKey(old)) {
            lowest = entry.frequency;
        }
    }

    @Override
    public void removed(Entry entry) {
        takeOut(entry);
        if (entry.frequency == lowest && !groups.containsKey(entry.frequency)) {
            lowest = groups.isEmpty() ? 0 : Collections.min(groups.keySet());
        }
    }

    @Override
    public Entry victim() {
        if (groups.isEmpty()) {
            return null;
        }
        return groups.get(lowest).values().iterator().next();
    }

    @Override
    public List<String> order() {
        List<Integer> counts = new ArrayList<>(groups.keySet());
        Collections.sort(counts);
        List<String> keys = new ArrayList<>();
        for (int count : counts) {
            keys.addAll(groups.get(count).keySet());
        }
        return keys;
    }

    private void takeOut(Entry entry) {
        LinkedHashMap<String, Entry> group = groups.get(entry.frequency);
        group.remove(entry.key);
        if (group.isEmpty()) {
            groups.remove(entry.frequency);
        }
    }
}
