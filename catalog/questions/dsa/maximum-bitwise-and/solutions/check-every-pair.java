class Solution {
    public int maximumBitwiseAnd(int[] nums) {
        int best = 0;
        for (int i = 0; i < nums.length - 1; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                int value = nums[i] & nums[j];
                best = Math.max(best, value);
            }
        }
        return best;
    }
}
