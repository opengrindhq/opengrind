class LRUCache {
    private final int capacity;
    private final List<int[]> pairs = new ArrayList<>();  // {key, value}, least recent first

    public LRUCache(int capacity) {
        this.capacity = capacity;
    }

    public int get(int key) {
        for (int i = 0; i < pairs.size(); i++) {
            int k = pairs.get(i)[0], v = pairs.get(i)[1];
            if (k == key) {
                pairs.remove(i);
                pairs.add(new int[] {k, v});
                return v;
            }
        }
        return -1;
    }

    public void put(int key, int value) {
        boolean found = false;
        for (int i = 0; i < pairs.size(); i++) {
            if (pairs.get(i)[0] == key) {
                pairs.remove(i);
                found = true;
                break;
            }
        }
        if (!found && pairs.size() == capacity) {
            int[] oldest = pairs.remove(0);
        }
        pairs.add(new int[] {key, value});
    }
}
