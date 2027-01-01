class Solution {
    public int deleteGreatestValue(int[][] grid) {
        // A value taken out becomes 0, which is smaller than every real value.
        int m = grid.length;
        int n = grid[0].length;
        int[][] rows = new int[m][];
        for (int i = 0; i < m; i++) {
            rows[i] = grid[i].clone();
        }
        int total = 0;
        for (int turn = 1; turn <= n; turn++) {
            int[] taken = new int[m];
            int[] spots = new int[m];
            int best = 0;
            for (int i = 0; i < m; i++) {
                int spot = 0;
                for (int j = 1; j < n; j++) {
                    if (rows[i][j] > rows[i][spot]) {
                        spot = j;
                    }
                }
                taken[i] = rows[i][spot];
                spots[i] = spot;
                rows[i][spot] = 0;
                best = Math.max(best, taken[i]);
            }
            total += best;
        }
        return total;
    }
}
