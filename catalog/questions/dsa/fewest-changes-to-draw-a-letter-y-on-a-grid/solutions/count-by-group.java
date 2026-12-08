class Solution {
    public int minimumOperationsToWriteY(int[][] grid) {
        int n = grid.length, mid = n / 2;
        int[] yCounts = new int[3], otherCounts = new int[3];
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                boolean onY = (r <= mid && (c == r || c == n - 1 - r)) || (c == mid && r >= mid);
                if (onY) yCounts[grid[r][c]]++;
                else otherCounts[grid[r][c]]++;
            }
        }
        int yTotal = yCounts[0] + yCounts[1] + yCounts[2];
        int otherTotal = otherCounts[0] + otherCounts[1] + otherCounts[2];
        int best = Integer.MAX_VALUE;
        for (int y = 0; y < 3; y++) {
            for (int o = 0; o < 3; o++) {
                if (y != o) best = Math.min(best, (yTotal - yCounts[y]) + (otherTotal - otherCounts[o]));
            }
        }
        return best;
    }
}
