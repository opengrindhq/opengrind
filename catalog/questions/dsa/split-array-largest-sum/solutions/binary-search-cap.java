class Solution {
    public int splitArray(int[] nums, int k) {
        long lo = 0, total = 0;
        for (int x : nums) {
            lo = Math.max(lo, x);
            total += x;
        }
        long hi = total;
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            // Count the parts needed when no part may go above mid.
            int parts = 1;
            long current = 0;
            for (int x : nums) {
                if (current + x > mid) {
                    parts++;
                    current = x;
                } else {
                    current += x;
                }
            }
            if (parts <= k) {
                hi = mid;  // mid works, so every larger cap does too; mid may still be the smallest
            } else {
                lo = mid + 1;  // mid fails, so every smaller cap does too
            }
        }
        return (int) lo;
    }
}
