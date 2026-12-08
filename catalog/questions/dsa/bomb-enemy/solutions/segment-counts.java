class Solution {
    public int maxEnemyKills(char[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[][] rowKills = new int[m][n];
        int[][] colKills = new int[m][n];
        for (int i = 0; i < m; i++) {
            int j = 0;
            while (j < n) {
                if (grid[i][j] == 'W') { j++; continue; }
                int end = j, count = 0;
                while (end < n && grid[i][end] != 'W') {
                    if (grid[i][end] == 'E') count++;
                    end++;
                }
                for (int k = j; k < end; k++) rowKills[i][k] = count;
                j = end;
            }
        }
        for (int j = 0; j < n; j++) {
            int i = 0;
            while (i < m) {
                if (grid[i][j] == 'W') { i++; continue; }
                int end = i, count = 0;
                while (end < m && grid[end][j] != 'W') {
                    if (grid[end][j] == 'E') count++;
                    end++;
                }
                for (int k = i; k < end; k++) colKills[k][j] = count;
                i = end;
            }
        }
        int best = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (grid[i][j] == '0') best = Math.max(best, rowKills[i][j] + colKills[i][j]);
        return best;
    }
}
