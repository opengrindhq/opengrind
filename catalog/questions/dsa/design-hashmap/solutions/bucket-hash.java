class MyHashMap {
    private static final int BUCKETS = 1000;
    // Each bucket is a list of {key, value} pairs.
    private final List<List<int[]>> _buckets = new ArrayList<>();

    public MyHashMap() {
        for (int b = 0; b < BUCKETS; b++) {
            _buckets.add(new ArrayList<>());
        }
    }

    public void put(int key, int value) {
        int place = key % BUCKETS;
        List<int[]> bucket = _buckets.get(place);
        for (int i = 0; i < bucket.size(); i++) {
            int[] pair = bucket.get(i);
            if (pair[0] == key) {
                pair[1] = value;
                return;
            }
        }
        int[] added = {key, value};
        bucket.add(added);
    }

    public int get(int key) {
        int place = key % BUCKETS;
        List<int[]> bucket = _buckets.get(place);
        for (int i = 0; i < bucket.size(); i++) {
            int[] pair = bucket.get(i);
            if (pair[0] == key) {
                return pair[1];
            }
        }
        return -1;
    }

    public void remove(int key) {
        int place = key % BUCKETS;
        List<int[]> bucket = _buckets.get(place);
        for (int i = 0; i < bucket.size(); i++) {
            int[] pair = bucket.get(i);
            if (pair[0] == key) {
                bucket.remove(i);
                return;
            }
        }
    }
}
