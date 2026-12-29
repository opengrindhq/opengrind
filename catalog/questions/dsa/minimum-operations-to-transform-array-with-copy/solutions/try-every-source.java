class Solution {
    public long minOperations(int[] a, int[] b) {
        a = a.clone();
        b = b.clone();
        Arrays.sort(a);
        Arrays.sort(b);
        int n = a.length;
        long best = Long.MAX_VALUE;
        for (int k = 0; k < n; k++) {
            // Write a[k] twice, then line a up with b, place by place.
            int[] lineup = new int[n + 1];
            for (int t = 0; t <= n; t++) lineup[t] = t <= k ? a[t] : a[t - 1];
            long before = 0, after = 0;
            for (int t = 0; t < k; t++) before += Math.abs(lineup[t] - b[t]);
            for (int t = k + 2; t <= n; t++) after += Math.abs(lineup[t] - b[t]);
            // The copied entry and its copy share their walk, so they cost one stretch.
            int source = a[k], small = b[k], large = b[k + 1];
            int spread = Math.max(source, large) - Math.min(source, small);
            long total = before + spread + after;
            best = Math.min(best, total);
        }
        return best + 1;
    }
}
