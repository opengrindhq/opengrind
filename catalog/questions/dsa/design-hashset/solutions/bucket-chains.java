class MyHashSet {
    private static final int BUCKETS = 1000;
    private final List<List<Integer>> buckets = new ArrayList<>();

    public MyHashSet() {
        for (int i = 0; i < BUCKETS; i++) {
            buckets.add(new ArrayList<>());
        }
    }

    public void add(int key) {
        List<Integer> bucket = buckets.get(key % BUCKETS);
        if (!bucket.contains(key)) {
            bucket.add(key);
        }
    }

    public void remove(int key) {
        buckets.get(key % BUCKETS).remove(Integer.valueOf(key));
    }

    public boolean contains(int key) {
        return buckets.get(key % BUCKETS).contains(key);
    }
}
