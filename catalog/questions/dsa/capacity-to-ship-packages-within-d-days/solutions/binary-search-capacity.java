class Solution {
    public int shipWithinDays(int[] weights, int days) {
        int lo = 0, total = 0;
        for (int w : weights) {
            lo = Math.max(lo, w);
            total += w;
        }
        int hi = total;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            // Count the days that greedy loading needs at capacity mid.
            int used = 1, load = 0;
            for (int w : weights) {
                if (load + w > mid) {
                    used++;
                    load = 0;
                }
                load += w;
            }
            if (used <= days) {
                hi = mid;  // mid fits, so every larger capacity does too; mid may still be the smallest
            } else {
                lo = mid + 1;  // mid needs too many days, so every smaller capacity does too
            }
        }
        return lo;
    }
}
