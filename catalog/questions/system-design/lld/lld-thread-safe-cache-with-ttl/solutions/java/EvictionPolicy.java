import java.util.List;

interface EvictionPolicy {
    /** The entry to push out of a full cache. */
    Entry victim(List<Entry> entries);
}
