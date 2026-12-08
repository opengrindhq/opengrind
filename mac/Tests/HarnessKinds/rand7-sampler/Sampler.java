class Sampler extends Rand7 {
    public Sampler() {}

    public boolean inRange(int count) {
        for (int i = 0; i < count; i++) {
            int r = rand7();
            if (r < 1 || r > 7) return false;
        }
        return true;
    }

    public int distinct(int count) {
        Set<Integer> seen = new HashSet<>();
        for (int i = 0; i < count; i++) seen.add(rand7());
        return seen.size();
    }
}
