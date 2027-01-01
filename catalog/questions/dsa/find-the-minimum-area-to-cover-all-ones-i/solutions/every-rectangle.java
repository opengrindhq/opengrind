class Solution {
    public int minimumArea(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int total = 0;
        for (int[] row : grid) {
            for (int cell : row) {
                if (cell == 1) total++;
            }
        }
        int best = m * n; // the whole grid always holds every 1
        for (int top = 0; top < m; top++) {
            for (int bottom = top; bottom < m; bottom++) {
                for (int left = 0; left < n; left++) {
                    for (int right = left; right < n; right++) {
                        int height = bottom - top + 1;
                        int width = right - left + 1;
                        int area = height * width;
                        int inside = 0;
                        for (int i = top; i <= bottom; i++) {
                            for (int j = left; j <= right; j++) {
                                if (grid[i][j] == 1) inside++;
                            }
                        }
                        if (inside == total) best = Math.min(best, area);
                    }
                }
            }
        }
        return best;
    }
}
