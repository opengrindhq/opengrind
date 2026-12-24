class Solution {
    public int maximumGap(int[] nums) {
        int n = nums.length;
        if (n < 2) return 0;
        int lo = Integer.MAX_VALUE;
        int hi = Integer.MIN_VALUE;
        for (int x : nums) {
            lo = Math.min(lo, x);
            hi = Math.max(hi, x);
        }
        if (lo == hi) return 0;
        int size = (hi - lo + n - 2) / (n - 1);
        int count = (hi - lo) / size + 1;
        int[] lows = new int[count];
        int[] highs = new int[count];
        boolean[] used = new boolean[count];
        for (int x : nums) {
            int above = x - lo;
            int b = above / size;
            if (!used[b]) {
                used[b] = true;
                lows[b] = x;
                highs[b] = x;
            } else {
                lows[b] = Math.min(lows[b], x);
                highs[b] = Math.max(highs[b], x);
            }
        }
        int best = 0;
        int prev = 0;
        boolean seen = false;
        for (int i = 0; i < count; i++) {
            if (!used[i]) continue;
            if (seen) {
                int gap = lows[i] - prev;
                best = Math.max(best, gap);
            }
            prev = highs[i];
            seen = true;
        }
        return best;
    }
}
