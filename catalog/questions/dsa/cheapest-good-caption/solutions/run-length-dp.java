class Solution {
    public String minCostGoodCaption(String caption) {
        final long BIG = 1L << 60;
        int n = caption.length();
        if (n < 3) return "";
        int[] s = new int[n];
        for (int i = 0; i < n; i++) s[i] = caption.charAt(i) - 'a';
        // F[k][i * 26 + c]: cheapest finish of positions i..n-1 when position i-1 holds letter c
        // and its run has length k (3 stands for three or more).
        long[][] F = new long[4][(n + 1) * 26];
        for (int c = 0; c < 26; c++) {
            F[1][n * 26 + c] = BIG;
            F[2][n * 26 + c] = BIG;
            F[3][n * 26 + c] = 0;
        }
        long[] cost = new long[26];
        long[] start = new long[26];
        for (int i = n - 1; i >= 0; i--) {
            for (int c = 0; c < 26; c++) {
                cost[c] = Math.abs(s[i] - c);
                start[c] = cost[c] + F[1][(i + 1) * 26 + c];
            }
            int i1 = 0;
            for (int c = 1; c < 26; c++) if (start[c] < start[i1]) i1 = c;
            long b1 = start[i1];
            long b2 = Long.MAX_VALUE;
            for (int c = 0; c < 26; c++) if (c != i1 && start[c] < b2) b2 = start[c];
            for (int c = 0; c < 26; c++) {
                int at = i * 26 + c, next = (i + 1) * 26 + c;
                F[1][at] = cost[c] + F[2][next];
                F[2][at] = cost[c] + F[3][next];
                long other = (c == i1) ? b2 : b1;
                F[3][at] = Math.min(cost[c] + F[3][next], other);
            }
        }
        long best = Long.MAX_VALUE;
        for (int d = 0; d < 26; d++) best = Math.min(best, Math.abs(s[0] - d) + F[1][26 + d]);
        if (best >= BIG) return "";
        StringBuilder out = new StringBuilder();
        int prev = -1, prevRun = 0;
        long value = best;
        for (int i = 0; i < n; i++) {
            for (int d = 0; d < 26; d++) {
                long c0 = Math.abs(s[i] - d);
                long total;
                int run;
                if (prev < 0) {
                    total = c0 + F[1][(i + 1) * 26 + d];
                    run = 1;
                } else if (d == prev) {
                    run = Math.min(prevRun + 1, 3);
                    total = c0 + F[run][(i + 1) * 26 + d];
                } else if (prevRun == 3) {
                    total = c0 + F[1][(i + 1) * 26 + d];
                    run = 1;
                } else {
                    continue;
                }
                if (total == value) {
                    out.append((char) ('a' + d));
                    prev = d;
                    prevRun = run;
                    value = total - c0;
                    break;
                }
            }
        }
        return out.toString();
    }
}
