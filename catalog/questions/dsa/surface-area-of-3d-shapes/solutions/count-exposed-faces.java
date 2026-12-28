class Solution {
    public int surfaceArea(int[][] grid) {
        int n = grid.length;
        int[][] dirs = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        int total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                int v = grid[i][j];
                if (v == 0) {
                    continue;
                }
                total += 2;  // top and bottom
                for (int[] d : dirs) {
                    int ni = i + d[0], nj = j + d[1];
                    int neighbour = (ni >= 0 && ni < n && nj >= 0 && nj < n) ? grid[ni][nj] : 0;
                    int exposed = Math.max(0, v - neighbour);  // the part of this wall that rises above the neighbour
                    total += exposed;
                }
            }
        }
        return total;
    }
}
