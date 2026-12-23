class Solution {
    public int findMaxConsecutiveOnes(int[] nums) {
        int best = 0;
        for (int start = 0; start < nums.length; start++) {
            int end = start;
            while (end < nums.length && nums[end] == 1) {
                end++;
            }
            int length = end - start;
            best = Math.max(best, length);
        }
        return best;
    }
}
