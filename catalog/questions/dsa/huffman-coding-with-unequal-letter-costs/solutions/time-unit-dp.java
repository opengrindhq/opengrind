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
        if (done == n && a == 0 && b == 0) return 0.0;
        if ((a == 0 && b == 0) || a + b > n - done) return Double.POSITIVE_INFINITY;
        if (seen[done][a][b]) return memo[done][a][b];
        double best = Double.POSITIVE_INFINITY;
        for (int k = 0; k <= a; k++) {
            int leaves = a - k;
            if (done + leaves > n) continue;
            best = Math.min(best, rest[done + leaves] + solve(done + leaves, b + k, k));
        }
        seen[done][a][b] = true;
        memo[done][a][b] = best;
        return best;
    }
}
