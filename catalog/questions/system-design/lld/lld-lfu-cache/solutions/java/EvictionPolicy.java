import java.util.List;

interface EvictionPolicy {
    void added(Entry entry);

    void used(Entry entry);

    void removed(Entry entry);

    /** The entry to evict next, or null if there is none. */
    Entry victim();

    List<String> order();
}
