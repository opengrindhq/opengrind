class Solution {
    public int maxCount(int m, int n, int[][] ops) {
        int[][] grid = new int[m][n];
        for (int[] op : ops) {
            int a = op[0], b = op[1];
            for (int r = 0; r < a; r++) {
                for (int c = 0; c < b; c++) {
                    grid[r][c] += 1;
                }
            }
        }
        int most = 0;
        int count = 0;
        for (int[] row : grid) {
            for (int value : row) {
                if (value > most) {
                    most = value;
                    count = 0;
                }
                if (value == most) {
                    count += 1;
                }
            }
        }
        return count;
    }
}
