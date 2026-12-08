class Solution {
    private final int cols;
    private final long total;
    private long freeCount;
    private final Map<Long, Long> moved = new HashMap<>();
    private final Random rng = new Random();

    public Solution(int m, int n) {
        cols = n;
        total = (long) m * n;
        freeCount = total;
    }

    public int[] flip() {
        long r = (long) (rng.nextDouble() * freeCount);
        long idx = lookup(r);
        freeCount--;
        moved.put(r, lookup(freeCount));
        return new int[] {(int) (idx / cols), (int) (idx % cols)};
    }

    public void reset() {
        freeCount = total;
        moved.clear();
    }

    private long lookup(long i) {
        return moved.containsKey(i) ? moved.get(i) : i;
    }
}
