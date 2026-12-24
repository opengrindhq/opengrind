class Solution {
    // fromLeft[c]: the most that can arrive in column c from itself or any column to its left.
    private long[] sweepFromLeft(long[] best) {
        long[] fromLeft = new long[best.length];
        fromLeft[0] = best[0];
        for (int c = 1; c < best.length; c++) {
            long arriving = fromLeft[c - 1] - 1; // one more column sideways, one point less
            fromLeft[c] = Math.max(best[c], arriving);
        }
        return fromLeft;
    }

    // fromRight[c]: the same, from itself or any column to its right.
    private long[] sweepFromRight(long[] best) {
        int n = best.length;
        long[] fromRight = new long[n];
        fromRight[n - 1] = best[n - 1];
        for (int c = n - 2; c >= 0; c--) {
            long arriving = fromRight[c + 1] - 1;
            fromRight[c] = Math.max(best[c], arriving);
        }
        return fromRight;
    }

    public long maxPoints(int[][] points) {
        int n = points[0].length;
        // best[c]: the highest score of a path that ends at column c.
        long[] best = new long[n];
        for (int c = 0; c < n; c++) best[c] = points[0][c];
        for (int r = 1; r < points.length; r++) {
            long[] fromLeft = sweepFromLeft(best);
            long[] fromRight = sweepFromRight(best);
            long[] nextBest = new long[n];
            for (int c = 0; c < n; c++) {
                long carried = Math.max(fromLeft[c], fromRight[c]);
                nextBest[c] = points[r][c] + carried;
            }
            best = nextBest;
        }
        long answer = best[0];
        for (long score : best) answer = Math.max(answer, score);
        return answer;
    }
}
