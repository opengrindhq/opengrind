class Solution {
    public int longestOnes(int[] nums, int k) {
        int best = 0;
        for (int start = 0; start < nums.length; start++) {
            int zeros = 0;
            for (int end = start; end < nums.length; end++) {
                if (nums[end] == 0) {
                    zeros++;
                    if (zeros > k) break;
                }
                int length = end - start + 1;
                best = Math.max(best, length);
            }
        }
        return best;
    }
}
