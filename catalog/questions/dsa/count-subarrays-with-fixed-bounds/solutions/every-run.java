class Solution {
    public long countSubarrays(int[] nums, int minK, int maxK) {
        long total = 0;
        int n = nums.length;
        for (int start = 0; start < n; start++) {
            int low = nums[start], high = nums[start];
            for (int end = start; end < n; end++) {
                low = Math.min(low, nums[end]);
                high = Math.max(high, nums[end]);
                if (low == minK && high == maxK) total++;
            }
        }
        return total;
    }
}
