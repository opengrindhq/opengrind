class Solution {
    public int[] maxEachRow(int[][] grid) {
        int[] result = new int[grid.length];
        for (int i = 0; i < grid.length; i++) {
            int[] row = grid[i];
            int best = row[0]; // a number from this row, never 0
            for (int j = 1; j < row.length; j++) {
                int value = row[j];
                if (value > best) {
                    best = value;
                }
            }
            result[i] = best;
        }
        return result;
    }
}
