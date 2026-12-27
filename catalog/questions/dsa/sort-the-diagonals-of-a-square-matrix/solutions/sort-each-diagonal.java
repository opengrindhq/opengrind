class Solution {
    public int[][] sortMatrix(int[][] grid) {
        int n = grid.length;
        int[][] result = new int[n][];
        for (int r = 0; r < n; r++) result[r] = grid[r].clone();
        // Diagonal d holds the cells where column minus row is d.
        for (int d = -(n - 1); d < n; d++) {
            // It starts in the first column when d is negative, and in the first row otherwise.
            int row = Math.max(0, -d), col = Math.max(0, d);
            List<Integer> values = new ArrayList<>();
            for (int r = row, c = col; r < n && c < n; r++, c++) values.add(grid[r][c]);
            List<Integer> ordered = new ArrayList<>(values);
            Collections.sort(ordered);
            // On or below the main diagonal (d <= 0) the largest comes first; above it the smallest does.
            if (d <= 0) Collections.reverse(ordered);
            int k = 0;
            for (int r = row, c = col; r < n && c < n; r++, c++) result[r][c] = ordered.get(k++);
        }
        return result;
    }
}
