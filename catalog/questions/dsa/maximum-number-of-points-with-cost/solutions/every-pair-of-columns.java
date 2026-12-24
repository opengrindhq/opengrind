class Solution {
    public long maxPoints(int[][] points) {
        int n = points[0].length;
        // best[k]: the highest score of a path that ends at column k.
        long[] best = new long[n];
        for (int c = 0; c < n; c++) best[c] = points[0][c];
        for (int r = 1; r < points.length; r++) {
            long[] nextBest = new long[n];
            for (int c = 0; c < n; c++) {
                long carried = best[c];
                for (int k = 0; k < n; k++) {
                    // What the score above column k is worth once it has moved to column c.
                    long arriving = best[k] - Math.abs(c - k);
                    carried = Math.max(carried, arriving);
                }
                nextBest[c] = points[r][c] + carried;
            }
            best = nextBest;
        }
        long answer = best[0];
        for (long score : best) answer = Math.max(answer, score);
        return answer;
    }
}
