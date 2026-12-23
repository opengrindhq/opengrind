class RandomizedSet {
    private final List<Integer> vals = new ArrayList<>();
    private final Map<Integer, Integer> pos = new HashMap<>();  // value -> its index in vals
    private final Random rng = new Random();

    public RandomizedSet() {
    }

    public boolean insert(int val) {
        if (pos.containsKey(val)) return false;
        pos.put(val, vals.size());
        vals.add(val);
        return true;
    }

    public boolean remove(int val) {
        Integer i = pos.remove(val);
        if (i == null) return false;
        int last = vals.remove(vals.size() - 1);
        if (i < vals.size()) {
            // Move the last value into the gap, so the list stays packed.
            vals.set(i, last);
            pos.put(last, i);
        }
        return true;
    }

    public int getRandom() {
        int pick = rng.nextInt(vals.size());
        return vals.get(pick);
    }
}
