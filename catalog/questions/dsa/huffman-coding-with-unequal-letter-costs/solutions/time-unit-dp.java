class Solution {
    private int n;
    private double[] rest;
    private double[][][] memo;
    private boolean[][][] seen;

    public double minExpectedTime(double[] probs) {
        n = probs.length;
        double[] sorted = probs.clone();
        Arrays.sort(sorted);
        double[] p = new double[n];
        for (int i = 0; i < n; i++) p[i] = sorted[n - 1 - i];
        rest = new double[n + 1];
        for (int j = n - 1; j >= 0; j--) rest[j] = rest[j + 1] + p[j];
        memo = new double[n + 1][n + 1][n + 1];
        seen = new boolean[n + 1][n + 1][n + 1];
        return Math.round(solve(0, 1, 0) * 100000) / 100000.0;
    }

    private double solve(int done, int a, int b) {
        if (a + b == 0) return done == n ? 0.0 : Double.POSITIVE_INFINITY;
        if (seen[done][a][b]) return memo[done][a][b];
        double best = Double.POSITIVE_INFINITY;
        int room = n - done - a - b;  // each split adds one position, and n is enough
        for (int k = 0; k <= Math.min(a, room); k++) {
            // k positions split into an A child and a B child; the other a - k become symbols.
            int finished = done + a - k;
            double waiting = rest[finished];  // everyone unfinished pays for the next unit
            int later = b + k;
            double after = solve(finished, later, k);
            best = Math.min(best, waiting + after);
        }
        seen[done][a][b] = true;
        memo[done][a][b] = best;
        return best;
    }
}
