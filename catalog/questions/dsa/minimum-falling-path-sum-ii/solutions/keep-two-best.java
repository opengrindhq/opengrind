class Solution {
    public int minFallingPathSum(int[][] grid) {
        int n = grid.length;
        // Cheapest sum ending in the row above, the column it ends in, and the cheapest one elsewhere.
        int best = 0, bestCol = -1, runnerUp = 0;
        for (int[] row : grid) {
            int[] costs = new int[n];
            for (int j = 0; j < n; j++) {
                costs[j] = row[j] + (j == bestCol ? runnerUp : best);
            }
            bestCol = 0;
            for (int j = 1; j < n; j++) {
                if (costs[j] < costs[bestCol]) bestCol = j;
            }
            best = costs[bestCol];
            runnerUp = Integer.MAX_VALUE;
            for (int j = 0; j < n; j++) {
                if (j != bestCol) runnerUp = Math.min(runnerUp, costs[j]);
            }
        }
        return best;
    }
}
