class Solution {
    public int[] searchRange(int[] nums, int target) {
        int start = firstAtLeast(nums, target);
        if (start == nums.length || nums[start] != target) {
            return new int[]{-1, -1};
        }
        int end = firstAtLeast(nums, target + 1) - 1;
        return new int[]{start, end};
    }

    private int firstAtLeast(int[] nums, int x) {
        int lo = 0, hi = nums.length;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int value = nums[mid];
            if (value < x) lo = mid + 1;  // mid and everything before it are below x
            else hi = mid;  // mid and everything after it are at least x
        }
        return lo;
    }
}
