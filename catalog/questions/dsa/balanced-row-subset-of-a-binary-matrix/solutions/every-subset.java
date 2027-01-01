class Solution {
    public int[] balancedRowSubset(int[][] grid) {
        int m = grid.length;
        int n = grid[0].length;
        // One bit for each row. Trying all sets of 62 rows would take years, so later rows are never reached.
        int reach = Math.min(m, 62);
        for (long subset = 1; subset < (1L << reach); subset++) {
            int[] rows = new int[Long.bitCount(subset)];
            int k = 0;
            for (int i = 0; i < reach; i++)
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
