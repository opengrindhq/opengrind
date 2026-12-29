class Solution {
    public int minOperations(int[] nums, int x, int y) {
        int gap = x - y;  // what a pick takes on top of the y every number loses
        long lo = 0, hi = 0;
        for (int v : nums) hi += v;  // a pick takes at least 1, so this many operations always work
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            if (enough(nums, y, gap, mid)) hi = mid;  // every larger count works too; mid may still be the smallest
            else lo = mid + 1;  // every smaller count fails too
        }
        return (int) lo;
    }

    private boolean enough(int[] nums, int y, int gap, long k) {
        long picks = 0;
        for (int v : nums) {
            long rem = v - k * y;
            if (rem > 0) {
                picks += (rem + gap - 1) / gap;  // round up: a leftover of 1 still costs a pick
                if (picks > k) return false;
            }
        }
        return true;
    }
}
