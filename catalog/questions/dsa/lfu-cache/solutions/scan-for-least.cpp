class LFUCache {
    struct Entry { int value, count, lastUse; };
    int capacity;
    unordered_map<int, Entry> entries;  // key -> its value, use count and tick of last use
    int tick = 0;

    void use(int key) {
        tick++;
        Entry& entry = entries[key];
        entry.count++;
        entry.lastUse = tick;
    }

public:
    LFUCache(int capacity) : capacity(capacity) {}

    int get(int key) {
        if (!entries.count(key)) return -1;
        use(key);
        Entry& entry = entries[key];
        return entry.value;
    }

    void put(int key, int value) {
        if (entries.count(key)) {
            Entry& entry = entries[key];
            entry.value = value;
            use(key);
            return;
        }
        if ((int)entries.size() >= capacity) {
            int victim = entries.begin()->first;
            Entry removed = entries.begin()->second;
            for (auto& [k, item] : entries) {
                if (item.count < removed.count ||
                    (item.count == removed.count && item.lastUse < removed.lastUse)) {
                    victim = k;
                    removed = item;
                }
            }
            entries.erase(victim);
        }
        tick++;
        Entry entry = {value, 1, tick};
        entries[key] = entry;
    }
};
