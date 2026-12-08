class Solution {
    public int[][] sortMatrix(int[][] grid) {
        int n = grid.length;
        int[][] result = new int[n][];
        for (int r = 0; r < n; r++) result[r] = grid[r].clone();
        // Diagonal d holds the cells where column minus row is d.
        for (int d = -(n - 1); d < n; d++) {
            int r0 = Math.max(0, -d), c0 = Math.max(0, d);
            List<Integer> values = new ArrayList<>();
            for (int r = r0, c = c0; r < n && c < n; r++, c++) values.add(grid[r][c]);
            Collections.sort(values);
            // On or below the main diagonal the values do not increase; above it they do not decrease.
            if (d <= 0) Collections.reverse(values);
            int k = 0;
            for (int r = r0, c = c0; r < n && c < n; r++, c++) result[r][c] = values.get(k++);
        }
        return result;
    }
}
