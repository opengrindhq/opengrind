class MyHashMap {
    // The index is the key; -1 marks a key with no value.
    private final int[] _values = new int[1000001];

    public MyHashMap() {
        int missing = -1;
        Arrays.fill(_values, missing);
    }

    public void put(int key, int value) {
        _values[key] = value;
    }

    public int get(int key) {
        int value = _values[key];
        return value;
    }

    public void remove(int key) {
        int missing = -1;
        _values[key] = missing;
    }
}
