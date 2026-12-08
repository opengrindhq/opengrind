class Solution {
    public long maxProfit(int[] a, int[] b, int k) {
        long[] total = new long[1024];
        for (int i = 0; i < a.length; i++) total[a[i]] += b[i];
        long[] best = new long[1024];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int v = 0; v < 1024; v++) {
            if (v > k || total[v] == 0) continue;
            long[] next = best.clone();
            for (int o = 0; o <= k; o++) {
                if (best[o] < 0) continue;
                int t = o | v;
                if (t <= k) next[t] = Math.max(next[t], best[o] + total[v]);
            }
            best = next;
        }
        long ans = 0;
        for (int o = 0; o <= k; o++) ans = Math.max(ans, best[o]);
        return ans;
    }
}
