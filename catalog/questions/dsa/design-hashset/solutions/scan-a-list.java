class MyHashSet {
    private final List<Integer> keys = new ArrayList<>();

    public MyHashSet() {
    }

    public void add(int key) {
        boolean missing = !keys.contains(key);
        if (missing) {
            keys.add(key);
        }
    }

    public void remove(int key) {
        boolean present = keys.contains(key);
        if (present) {
            keys.remove(Integer.valueOf(key));  // the key itself, not a position
        }
    }

    public boolean contains(int key) {
        return keys.contains(key);
    }
}
