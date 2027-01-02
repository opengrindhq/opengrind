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
        for (int yValue = 0; yValue < 3; yValue++) {
            for (int otherValue = 0; otherValue < 3; otherValue++) {
                if (yValue == otherValue) continue;
                int yChanges = yTotal - yCounts[yValue];
                int otherChanges = otherTotal - otherCounts[otherValue];
                int cost = yChanges + otherChanges;
                best = Math.min(best, cost);
            }
        }
        return best;
    }
}
