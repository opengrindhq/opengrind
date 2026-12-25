class Solution {
    public long gridGame(int[][] grid) {
        int n = grid[0].length;
        long best = Long.MAX_VALUE;
        for (int j = 0; j < n; j++) {
            // The first robot turns down at column j; zero every cell it walks on.
            int[] top = grid[0].clone();
            int[] bottom = grid[1].clone();
            for (int c = 0; c <= j; c++) top[c] = 0;
            for (int c = j; c < n; c++) bottom[c] = 0;
            // Try every turning column for the second robot, adding up its route from scratch.
            long second = 0;
            for (int k = 0; k < n; k++) {
                long total = 0;
                for (int c = 0; c <= k; c++) total += top[c];
                for (int c = k; c < n; c++) total += bottom[c];
                second = Math.max(second, total);
            }
            best = Math.min(best, second);
        }
        return best;
    }
}
