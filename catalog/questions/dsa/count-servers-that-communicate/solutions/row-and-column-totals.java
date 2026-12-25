class Solution {
    public int countServers(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[] rows = new int[m];
        int[] cols = new int[n];
        // First pass: each server adds one to its row's total and one to its column's.
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (grid[i][j] == 1) {
                    rows[i]++;
                    cols[j]++;
                }
        int total = 0;
        // Second pass: a server has company when either total is more than itself.
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (grid[i][j] == 1) {
                    int inRow = rows[i], inCol = cols[j];
                    if (inRow > 1 || inCol > 1) total++;
                }
        return total;
    }
}
