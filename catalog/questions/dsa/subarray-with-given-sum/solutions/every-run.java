class Solution {
    public int[] subarrayWithGivenSum(int[] nums, long target) {
        int n = nums.length;
        for (int start = 0; start < n; start++) {
            long total = 0;
            for (int end = start; end < n; end++) {
                total += nums[end];  // the sum of the run from start to end
                if (total == target) {
                    return new int[]{start, end};
                }
            }
        }
        return new int[]{-1, -1};
    }
}
