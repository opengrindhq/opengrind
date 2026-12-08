class Solution {
    public int maxScore(int[] lengths, int k, int m) {
        int n = lengths.length;
        long[] q = new long[n + 1];
        for (int i = 0; i < n; i++) q[i + 1] = q[i] + lengths[i] + 1;
        int[] dp = new int[n + 1];
        int[] starts = new int[n + 1];
        int[] fits = new int[n + 1];
        int ah = 0, at = 0, fh = 0, ft = 0;
        int lo = 0, t = -1, pushed = 0;
        for (int j = 1; j <= n; j++) {
            while (q[lo] < q[j] - 1 - k) lo++;
            long thr = q[j] - 1 - k + m;
            while (t + 1 <= j - 1 && q[t + 1] <= thr) t++;
            while (at > ah && dp[starts[at - 1]] <= dp[j - 1]) at--;
            starts[at++] = j - 1;
            int s = Math.max(lo, t + 1);
            while (at > ah && starts[ah] < s) ah++;
            int best = Integer.MIN_VALUE;
            if (at > ah) best = dp[starts[ah]] - 1;
            while (pushed <= t) {
                while (ft > fh && dp[fits[ft - 1]] <= dp[pushed]) ft--;
                fits[ft++] = pushed;
                pushed++;
            }
            while (ft > fh && fits[fh] < lo) fh++;
            if (ft > fh) best = Math.max(best, dp[fits[fh]] + 1);
            dp[j] = best;
        }
        return dp[n];
    }
}
