class Solution {
    public int maximalNetworkRank(int n, int[][] roads) {
        int[] degree = new int[n];
        boolean[][] joined = new boolean[n][n];
        for (int[] road : roads) {
            degree[road[0]]++;
            degree[road[1]]++;
            joined[road[0]][road[1]] = true;
            joined[road[1]][road[0]] = true;
        }
        int best = 0;
        for (int x = 0; x < n; x++) {
            for (int y = x + 1; y < n; y++) {
                int rank = degree[x] + degree[y];
                if (joined[x][y]) rank--;  // the shared road is counted once
                best = Math.max(best, rank);
            }
        }
        return best;
    }
}
