class Solution {
    public long continuousSubarrays(int[] nums) {
        long total = 0;
        for (int start = 0; start < nums.length; start++) {
            int low = nums[start];
            int high = nums[start];
            int count = 0; // the runs from this start that count
            for (int end = start; end < nums.length; end++) {
                low = Math.min(low, nums[end]);
                high = Math.max(high, nums[end]);
                int span = high - low;
                if (span > 2) {
                    break; // every longer run holds these two values too
                }
                count++;
            }
            total += count;
        }
        return total;
    }
}
