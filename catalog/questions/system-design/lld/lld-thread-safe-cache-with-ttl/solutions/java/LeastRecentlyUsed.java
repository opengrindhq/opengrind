import java.util.List;

/** Picks the entry that was used longest ago. */
class LeastRecentlyUsed implements EvictionPolicy {
    @Override
    public Entry victim(List<Entry> entries) {
        Entry oldest = entries.get(0);
        for (Entry entry : entries) {
            if (entry.lastUsed < oldest.lastUsed) {
                oldest = entry;
            }
        }
        return oldest;
    }
}
