class Solution {
    public long maxScore(int[] points, int m) {
        int n = points.length;
        final long NEG = -(1L << 62);
        long cap = (long) m + 1;
        long top = 0;
        for (int p : points) top = Math.max(top, p);
        long lo = 0, hi = (long) m * top / n + 1;
        while (hi - lo > 1) {
            long target = (lo + hi) / 2;
            // Feasibility of the target: visits needed per cell, then the heaviest independent set per end.
            long[] need = new long[n];
            long[] wgt = new long[n];
            for (int i = 0; i < n; i++) {
                long visits = (target + points[i] - 1) / points[i];
                need[i] = Math.min(cap, visits);
            }
            for (int i = 0; i < n; i++) wgt[i] = need[i] > 2 ? need[i] - 2 : 0;
            wgt[n - 1] = need[n - 1] > 1 ? need[n - 1] - 1 : 0;
            // su[i]: heaviest independent set on [i, n-1] with cell i not chosen; sc[i]: with it chosen.
            long[] su = new long[n + 1];
            long[] sc = new long[n + 1];
            sc[n] = NEG;
            long nu = 0, nc = NEG;
            for (int i = n - 1; i >= 0; i--) {
                long newU = Math.max(nu, nc);
                long newC = wgt[i] + nu;
                nu = newU;
                nc = newC;
                su[i] = nu;
                sc[i] = nc;
            }
            // pu, pc: the same for the prefix [0, e-1] with the weights need - 1
            boolean ok = false;
            long pu = 0, pc = NEG;
            long base = 2L * n - 1;
            for (int e = 0; e < n; e++) {
                long mw = Math.max(pu + Math.max(su[e], sc[e]), pc + su[e]);
                if (base - e + 2 * mw <= m) {
                    ok = true;
                    break;
                }
                long v = need[e];
                long ae = v > 1 ? v - 1 : 0;
                long newU = Math.max(pu, pc);
                long newC = pu + ae;
                pu = newU;
                pc = newC;
            }
            if (ok) lo = target;
            else hi = target;
        }
        return lo;
    }
}
