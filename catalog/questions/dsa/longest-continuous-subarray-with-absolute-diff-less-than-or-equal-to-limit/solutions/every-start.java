class Solution {
    public int longestSubarray(int[] nums, int limit) {
        int best = 0;
        for (int start = 0; start < nums.length; start++) {
            int low = nums[start];
            int high = nums[start];
            int length = 0; // the longest run from this start that fits
            for (int end = start; end < nums.length; end++) {
                low = Math.min(low, nums[end]);
                high = Math.max(high, nums[end]);
                int spread = high - low;
                if (spread > limit) {
                    break; // every longer run holds these two values too
                }
                length = end - start + 1;
            }
            best = Math.max(best, length);
        }
        return best;
    }
}
