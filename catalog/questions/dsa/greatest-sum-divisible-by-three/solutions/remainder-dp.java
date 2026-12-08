class Solution {
    public int maxSumDivThree(int[] nums) {
        long neg = Long.MIN_VALUE / 4;
        // best[r]: the largest sum of a chosen set whose remainder mod 3 is r (neg if there is none yet).
        long[] best = {0, neg, neg};
        for (int x : nums) {
            long[] nxt = best.clone();
            for (int r = 0; r < 3; r++) {
                if (best[r] == neg) continue;
                int t = (r + x) % 3;
                nxt[t] = Math.max(nxt[t], best[r] + x);
            }
            best = nxt;
        }
        return (int) best[0];
    }
}
