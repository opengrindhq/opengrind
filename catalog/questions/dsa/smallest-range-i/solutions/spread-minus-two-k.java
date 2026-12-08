class Solution {
    public int smallestRangeI(int[] nums, int k) {
        int lo = Integer.MAX_VALUE;
        int hi = Integer.MIN_VALUE;
        for (int x : nums) {
            lo = Math.min(lo, x);
            hi = Math.max(hi, x);
        }
        // Each end moves inward by k. The spread can't go below zero.
        return Math.max(0, hi - lo - 2 * k);
    }
}
