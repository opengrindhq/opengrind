class Solution {
    public int deleteGreatestValue(int[][] grid) {
        int m = grid.length;
        int n = grid[0].length;
        int[][] rows = new int[m][];
        for (int i = 0; i < m; i++) {
            rows[i] = grid[i].clone();
            Arrays.sort(rows[i]);
        }
        int total = 0;
        for (int j = n - 1; j >= 0; j--) {
            int best = 0;
            for (int i = 0; i < m; i++) {
                best = Math.max(best, rows[i][j]);
            }
            total += best;
        }
        return total;
    }
}
