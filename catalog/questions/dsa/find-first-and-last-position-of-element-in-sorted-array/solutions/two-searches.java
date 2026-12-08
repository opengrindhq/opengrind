class Solution {
    public int[] searchRange(int[] nums, int target) {
        int start = firstAtLeast(nums, target);
        if (start == nums.length || nums[start] != target) {
            return new int[]{-1, -1};
        }
        return new int[]{start, firstAtLeast(nums, target + 1) - 1};
    }

    private int firstAtLeast(int[] nums, int x) {
        int lo = 0, hi = nums.length;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (nums[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
