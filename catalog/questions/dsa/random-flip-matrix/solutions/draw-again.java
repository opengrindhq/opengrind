class Solution {
    private final int rows;
    private final int cols;
    private final Set<Integer> taken = new HashSet<>();
    private final Random rng = new Random();

    public Solution(int m, int n) {
        rows = m;
        cols = n;
    }

    public int[] flip() {
        // Draw until the cell is still 0. add returns false when the cell is already there.
        for (int draws = 1; ; draws++) {
            int row = rng.nextInt(rows);
            int col = rng.nextInt(cols);
            if (taken.add(row * cols + col)) {
                return new int[] {row, col};
            }
        }
    }

    public void reset() {
        taken.clear();
    }
}
