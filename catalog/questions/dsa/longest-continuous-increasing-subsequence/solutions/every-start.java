class Solution {
    public int findLengthOfLCIS(int[] nums) {
        int best = 1;
        for (int start = 0; start < nums.length; start++) {
            int end = start + 1;
            while (end < nums.length && nums[end] > nums[end - 1]) {
                end++;
            }
            int length = end - start;
            best = Math.max(best, length);
        }
        return best;
    }
}
