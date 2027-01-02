class Solution {
    public int[] zigzagTraversal(int[][] grid) {
        int cells = 0;
        for (int[] row : grid) {
            cells += row.length;
        }
        int[] kept = new int[(cells + 1) / 2];
        int count = 0;
        boolean keep = true; // set once, before the first row: it carries on from row to row
        for (int r = 0; r < grid.length; r++) {
            int width = grid[r].length;
            for (int step = 0; step < width; step++) {
                int c = r % 2 == 0 ? step : width - 1 - step;
                int value = grid[r][c];
                if (keep) {
                    kept[count++] = value;
                }
                keep = !keep;
            }
        }
        return kept;
    }
}
