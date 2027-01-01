class Solution {
    public int[] balancedRowSubset(int[][] grid) {
        int m = grid.length;
        int n = grid[0].length;
        // Only a few dozen rows could ever finish, so the bits of a long are enough.
        for (long subset = 1; subset < (1L << m); subset++) {
            int[] rows = new int[Long.bitCount(subset)];
            int k = 0;
            for (int i = 0; i < m; i++)
                if ((subset >> i & 1) == 1) rows[k++] = i;
            int limit = rows.length / 2;
            int[] sums = new int[n];
            for (int i : rows)
                for (int j = 0; j < n; j++) sums[j] += grid[i][j];
            int most = 0;
            for (int ones : sums) most = Math.max(most, ones);
            if (most <= limit) return rows;
        }
        return new int[0];
    }
}
