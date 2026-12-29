class Solution {
    public long minMaxSubarraySum(int[] nums, int k) {
        int n = nums.length;
        long total = 0;
        for (int start = 0; start < n; start++) {
            int low = nums[start], high = nums[start];
            for (int end = start; end < Math.min(n, start + k); end++) {
                int value = nums[end];
                low = Math.min(low, value);
                high = Math.max(high, value);
                int added = high + low;
                total += added;
            }
        }
        return total;
    }
}
