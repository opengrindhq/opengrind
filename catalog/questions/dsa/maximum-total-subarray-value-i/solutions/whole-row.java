class Solution {
    public long maxTotalValue(int[] nums, int k) {
        int hi = nums[0], lo = nums[0];
        for (int x : nums) {
            hi = Math.max(hi, x);
            lo = Math.min(lo, x);
        }
        return (long) k * ((long) hi - lo);
    }
}
