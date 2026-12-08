class Solution {
    public long minOperations(int[] a, int[] b) {
        Arrays.sort(a);
        Arrays.sort(b);
        int n = a.length;
        long[] pre = new long[n + 1];
        long[] suf = new long[n + 1];
        for (int t = 0; t < n; t++) pre[t + 1] = pre[t] + Math.abs((long) a[t] - b[t]);
        for (int t = n - 2; t >= 0; t--) suf[t] = suf[t + 1] + Math.abs((long) a[t + 1] - b[t + 2]);
        long best = Long.MAX_VALUE;
        for (int k = 0; k < n; k++) {
            long cost = pre[k] + suf[k] + Math.max(a[k], b[k + 1]) - Math.min(a[k], b[k]);
            best = Math.min(best, cost);
        }
        return best + 1;
    }
}
