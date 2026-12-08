class Solution {
    public long maxPoints(int[][] points) {
        int n = points[0].length;
        long[] best = new long[n];
        for (int c = 0; c < n; c++) best[c] = points[0][c];
        for (int r = 1; r < points.length; r++) {
            // fromLeft[c]: best score carried into column c from the left, paying one per column.
            long[] fromLeft = new long[n];
            long[] fromRight = new long[n];
            fromLeft[0] = best[0];
            for (int c = 1; c < n; c++) fromLeft[c] = Math.max(best[c], fromLeft[c - 1] - 1);
            fromRight[n - 1] = best[n - 1];
            for (int c = n - 2; c >= 0; c--) fromRight[c] = Math.max(best[c], fromRight[c + 1] - 1);
            long[] next = new long[n];
            for (int c = 0; c < n; c++) next[c] = points[r][c] + Math.max(fromLeft[c], fromRight[c]);
            best = next;
        }
        long answer = best[0];
        for (long v : best) answer = Math.max(answer, v);
        return answer;
    }
}
