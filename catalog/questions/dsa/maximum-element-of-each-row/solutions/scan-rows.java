class Solution {
    public int[] maxEachRow(int[][] grid) {
        int[] result = new int[grid.length];
        for (int i = 0; i < grid.length; i++) {
            int best = grid[i][0];
            for (int j = 1; j < grid[i].length; j++) {
                best = Math.max(best, grid[i][j]);
            }
            result[i] = best;
        }
        return result;
    }
}
