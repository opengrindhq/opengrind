class Solution {
    public int[][] largestLocal(int[][] grid) {
        int n = grid.length;
        int[][] res = new int[n - 2][n - 2];
        for (int r = 0; r < n - 2; r++) {
            for (int c = 0; c < n - 2; c++) {
                int mx = 0;
                for (int dr = 0; dr < 3; dr++) {
                    for (int dc = 0; dc < 3; dc++) {
                        int val = grid[r + dr][c + dc];
                        if (val > mx) {
                            mx = val;
                        }
                    }
                }
                res[r][c] = mx;
            }
        }
        return res;
    }
}
