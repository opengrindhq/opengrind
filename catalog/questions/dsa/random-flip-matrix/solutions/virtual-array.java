class Solution {
    private final int cols;
    private final long total;
    private long free;
    // slot -> the cell moved into it. A slot not in here stands for the cell with its own number.
    private final Map<Long, Long> moved = new HashMap<>();
    private final Random rng = new Random();

    public Solution(int m, int n) {
        cols = n;
        total = (long) m * n;
        free = total;
    }

    public int[] flip() {
        long slot = (long) (rng.nextDouble() * free);
        long cell = lookup(slot);
        free--;
        // The last slot drops out of the range, so its cell moves into the drawn slot.
        long lastSlot = free;
        long lastCell = lookup(lastSlot);
        moved.put(slot, lastCell);
        return new int[] {(int) (cell / cols), (int) (cell % cols)};
    }

    public void reset() {
        free = total;
        moved.clear();
    }

    private long lookup(long slot) {
        return moved.containsKey(slot) ? moved.get(slot) : slot;
    }
}
