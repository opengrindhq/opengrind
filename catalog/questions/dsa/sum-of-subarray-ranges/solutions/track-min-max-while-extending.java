class Solution {
    public long subArrayRanges(int[] nums) {
        int n = nums.length;
        long total = 0;
        for (int start = 0; start < n; start++) {
            int low = nums[start], high = nums[start];
            for (int end = start; end < n; end++) {
                int value = nums[end];
                low = Math.min(low, value);
                high = Math.max(high, value);
                long gap = (long) high - low;
                total += gap;
            }
        }
        return total;
    }
}
