class MyHashMap {
    // Each pair is {key, value}.
    private final List<int[]> pairs = new ArrayList<>();

    public MyHashMap() {
    }

    public void put(int key, int value) {
        for (int i = 0; i < pairs.size(); i++) {
            int[] pair = pairs.get(i);
            if (pair[0] == key) {
                pair[1] = value;
                return;
            }
        }
        int[] added = {key, value};
        pairs.add(added);
    }

    public int get(int key) {
        for (int i = 0; i < pairs.size(); i++) {
            int[] pair = pairs.get(i);
            if (pair[0] == key) {
                return pair[1];
            }
        }
        return -1;
    }

    public void remove(int key) {
        for (int i = 0; i < pairs.size(); i++) {
            int[] pair = pairs.get(i);
            if (pair[0] == key) {
                pairs.remove(i);
                return;
            }
        }
    }
}
