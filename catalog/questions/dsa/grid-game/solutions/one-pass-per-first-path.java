class Solution {
    public long gridGame(int[][] grid) {
        int n = grid[0].length;
        long best = Long.MAX_VALUE;
        for (int j = 0; j < n; j++) {
            int[] top = grid[0].clone();
            int[] bottom = grid[1].clone();
            for (int c = 0; c <= j; c++) top[c] = 0;
            for (int c = j; c < n; c++) bottom[c] = 0;
            // One sweep finds the second robot's best turning column for this first path.
            long prefix = 0, suffix = 0;
            for (int v : bottom) suffix += v;
            long second = 0;
            for (int k = 0; k < n; k++) {
                prefix += top[k];
                long total = prefix + suffix;
                second = Math.max(second, total);
                suffix -= bottom[k];
            }
            best = Math.min(best, second);
        }
        return best;
    }
}
