class Solution {
    public int[][] restoreMatrix(int[] rowSum, int[] colSum) {
        int[] rows = rowSum.clone();  // what each row still needs
        int[] cols = colSum.clone();  // what each column still needs
        int[][] grid = new int[rows.length][cols.length];
        for (int i = 0; i < rows.length; i++) {
            for (int j = 0; j < cols.length; j++) {
                int rowNeeds = rows[i];
                int colNeeds = cols[j];
                int put = Math.min(rowNeeds, colNeeds);
                grid[i][j] = put;
                rows[i] -= put;
                cols[j] -= put;
            }
        }
        return grid;
    }
}
