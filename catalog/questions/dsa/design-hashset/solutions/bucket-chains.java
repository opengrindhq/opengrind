class MyHashSet {
    private static final int BUCKETS = 1000;
    private final List<List<Integer>> buckets = new ArrayList<>();

    public MyHashSet() {
        for (int i = 0; i < BUCKETS; i++) {
            buckets.add(new ArrayList<>());
        }
    }

    public void add(int key) {
        int slot = key % BUCKETS;
        List<Integer> bucket = buckets.get(slot);
        boolean missing = !bucket.contains(key);
        if (missing) {
            bucket.add(key);
        }
    }

    public void remove(int key) {
        int slot = key % BUCKETS;
        List<Integer> bucket = buckets.get(slot);
        boolean present = bucket.contains(key);
        if (present) {
            bucket.remove(Integer.valueOf(key));  // the key itself, not a position
        }
    }

    public boolean contains(int key) {
        int slot = key % BUCKETS;
        List<Integer> bucket = buckets.get(slot);
        return bucket.contains(key);
    }
}
