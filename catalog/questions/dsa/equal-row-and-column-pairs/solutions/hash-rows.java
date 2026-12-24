class Solution {
    public int equalPairs(int[][] grid) {
        int n = grid.length;
        // Each row, as a string of its numbers, is a key; rowCounts holds how many rows have each key.
        Map<String, Integer> rowCounts = new HashMap<>();
        for (int[] row : grid) {
            String key = Arrays.toString(row);
            rowCounts.merge(key, 1, Integer::sum);
        }
        int count = 0;
        for (int c = 0; c < n; c++) {
            int[] column = new int[n];
            for (int k = 0; k < n; k++) {
                column[k] = grid[k][c];
            }
            int found = rowCounts.getOrDefault(Arrays.toString(column), 0); // the rows equal to this column
            count += found;
        }
        return count;
    }
}
