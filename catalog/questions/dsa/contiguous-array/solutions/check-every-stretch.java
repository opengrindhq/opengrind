class Solution {
    public int findMaxLength(int[] nums) {
        int best = 0;
        for (int start = 0; start < nums.length; start++) {
            int ones = 0, zeros = 0;
            for (int end = start; end < nums.length; end++) {
                if (nums[end] == 1) {
                    ones++;
                } else {
                    zeros++;
                }
                if (ones == zeros) {
                    int length = end - start + 1;
                    best = Math.max(best, length);
                }
            }
        }
        return best;
    }
}
