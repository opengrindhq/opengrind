class Solution {
    public int countServers(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[] rows = new int[m];
        int[] cols = new int[n];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (grid[i][j] == 1) {
                    rows[i]++;
                    cols[j]++;
                }
        int total = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                // A server has company when another server shares its row or its column.
                if (grid[i][j] == 1 && (rows[i] > 1 || cols[j] > 1)) total++;
        return total;
    }
}
