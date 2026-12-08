class Solution {
    public int minOperations(int[] nums, int x, int y) {
        long lo = 0, hi = 0;
        for (int v : nums) hi += v;
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            if (enough(nums, x, y, mid)) hi = mid;
            else lo = mid + 1;
        }
        return (int) lo;
    }

    private boolean enough(int[] nums, int x, int y, long k) {
        long picks = 0;
        for (int v : nums) {
            long rem = v - k * y;
            if (rem > 0) {
                picks += (rem + (x - y) - 1) / (x - y);
                if (picks > k) return false;
            }
        }
        return true;
    }
}
