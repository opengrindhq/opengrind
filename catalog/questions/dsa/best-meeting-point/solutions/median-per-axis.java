class Solution {
    public int minTotalDistance(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        List<Integer> rows = new ArrayList<>();
        List<Integer> cols = new ArrayList<>();
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                if (grid[r][c] == 1) rows.add(r);
        for (int c = 0; c < n; c++)
            for (int r = 0; r < m; r++)
                if (grid[r][c] == 1) cols.add(c);
        return spread(rows) + spread(cols);
    }

    private static int spread(List<Integer> values) {
        int median = values.get(values.size() / 2);
        int total = 0;
        for (int v : values) total += Math.abs(v - median);
        return total;
    }
}
