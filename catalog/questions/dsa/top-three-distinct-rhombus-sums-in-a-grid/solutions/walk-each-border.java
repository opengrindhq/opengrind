class Solution {
    public int[] getBiggestThree(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        TreeSet<Integer> sums = new TreeSet<>();
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                sums.add(grid[r][c]);
                for (int k = 1; r - k >= 0 && r + k < m && c - k >= 0 && c + k < n; k++) {
                    int top = r - k, bottom = r + k, left = c - k, right = c + k;
                    int total = 0;
                    // Walk the four sides at once, clockwise. Each side starts on a corner and stops before the next one.
                    for (int t = 0; t < k; t++) {
                        total += grid[top + t][c + t] + grid[r + t][right - t];
                        total += grid[bottom - t][c - t] + grid[r - t][left + t];
                    }
                    sums.add(total);
                }
            }
        }
        return firstThree(sums);
    }

    private int[] firstThree(TreeSet<Integer> sums) {
        int[] best = new int[Math.min(3, sums.size())];
        int i = 0;
        for (int value : sums.descendingSet()) {
            if (i == best.length) break;
            best[i++] = value;
        }
        return best;
    }
}
