class Solution {
    public long minJumpCost(int[] a, int[] b, int k) {
        final long INF = 1000000000000000000L;
        int n = a.length;
        long[] best = new long[n];  // best[i]: cheapest way to stand on i with the jumps allowed so far
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int jump = 1; jump <= k; jump++) {
            long[] nxt = best.clone();  // using fewer jumps is still allowed
            for (int j = 1; j < n; j++) {
                for (int i = 0; i < j; i++) {
                    long gap = a[i] - a[j];
                    long offer = best[i] + gap * gap + b[j];
                    nxt[j] = Math.min(nxt[j], offer);
                }
            }
            best = nxt;
        }
        return best[n - 1];
    }
}
