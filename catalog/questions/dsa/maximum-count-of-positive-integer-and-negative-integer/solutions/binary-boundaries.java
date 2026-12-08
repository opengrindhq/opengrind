class Solution {
    public int maximumCount(int[] nums) {
        int negatives = firstAtLeast(nums, 0);
        int positives = nums.length - firstAbove(nums, 0);
        return Math.max(negatives, positives);
    }

    // Index of the first value that is zero or more, in a sorted array.
    private int firstAtLeast(int[] nums, int target) {
        int lo = 0, hi = nums.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (nums[mid] < target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    // Index of the first value above the target, in a sorted array.
    private int firstAbove(int[] nums, int target) {
        int lo = 0, hi = nums.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (nums[mid] <= target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
