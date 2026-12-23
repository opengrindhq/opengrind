class LFUCache {
    private final int capacity;
    private final Map<Integer, int[]> entries = new HashMap<>();  // key -> {value, use count, tick of last use}
    private int tick = 0;

    public LFUCache(int capacity) {
        this.capacity = capacity;
    }

    private void use(int key) {
        tick++;
        int[] entry = entries.get(key);
        entry[1]++;
        entry[2] = tick;
    }

    public int get(int key) {
        if (!entries.containsKey(key)) return -1;
        use(key);
        int[] entry = entries.get(key);
        return entry[0];
    }

    public void put(int key, int value) {
        if (entries.containsKey(key)) {
            int[] entry = entries.get(key);
            entry[0] = value;
            use(key);
            return;
        }
        if (entries.size() >= capacity) {
            int victim = -1;
            int[] removed = null;
            for (Map.Entry<Integer, int[]> pair : entries.entrySet()) {
                int[] item = pair.getValue();
                if (removed == null || item[1] < removed[1] || (item[1] == removed[1] && item[2] < removed[2])) {
                    victim = pair.getKey();
                    removed = item;
                }
            }
            entries.remove(victim);
        }
        tick++;
        int[] entry = {value, 1, tick};
        entries.put(key, entry);
    }
}
