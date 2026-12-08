class Solution {
    public int missingElement(int[] nums, int k) {
        int lo = 0, hi = nums.length;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (nums[mid] - nums[0] - mid >= k) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return nums[0] + k + lo - 1;
    }
}
