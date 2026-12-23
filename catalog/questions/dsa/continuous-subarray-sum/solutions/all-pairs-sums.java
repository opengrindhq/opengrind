class Solution {
    public boolean checkSubarraySum(int[] nums, int k) {
        int n = nums.length;
        for (int start = 0; start < n; start++) {
            long total = 0;
            for (int end = start; end < n; end++) {
                total += nums[end];  // the sum of the run from start to end
                long remainder = total % k;
                if (end > start && remainder == 0) return true;
            }
        }
        return false;
    }
}
