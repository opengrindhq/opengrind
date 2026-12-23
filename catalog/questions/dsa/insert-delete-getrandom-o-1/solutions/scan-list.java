class RandomizedSet {
    private final List<Integer> vals = new ArrayList<>();
    private final Random rng = new Random();

    public RandomizedSet() {
    }

    public boolean insert(int val) {
        if (vals.contains(val)) return false;
        vals.add(val);
        return true;
    }

    public boolean remove(int val) {
        int i = vals.indexOf(val);
        if (i < 0) return false;
        vals.remove(i);  // every value after it shifts one place left
        return true;
    }

    public int getRandom() {
        int pick = rng.nextInt(vals.size());
        return vals.get(pick);
    }
}
