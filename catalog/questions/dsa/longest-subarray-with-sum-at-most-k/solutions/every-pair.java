class Solution {
    public int longestSubarraySumAtMostK(int[] nums, int k) {
        int best = 0;
        int n = nums.length;
        for (int start = 0; start < n; start++) {
            long total = 0;
            int longest = 0;  // the longest run from this start with a sum of at most k
            for (int end = start; end < n; end++) {
                total += nums[end];
                if (total <= k) longest = end - start + 1;
            }
            best = Math.max(best, longest);
        }
        return best;
    }
}
