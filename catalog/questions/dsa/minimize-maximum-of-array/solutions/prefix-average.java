class Solution {
    public int minimizeArrayValue(int[] nums) {
        long best = 0, total = 0;
        for (int size = 1; size <= nums.length; size++) {
            total += nums[size - 1];
            // The first `size` values keep this many units between them, so one must reach their average, rounded up.
            long needed = (total + size - 1) / size;
            best = Math.max(best, needed);
        }
        return (int) best;
    }
}
