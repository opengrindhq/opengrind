class Solution {
    public int findMaximumXor(int[] nums) {
        int best = 0;
        for (int i = 0; i < nums.length; i++) {
            for (int j = i; j < nums.length; j++) {
                int value = nums[i] ^ nums[j];  // a 1 in every place where the two numbers differ
                best = Math.max(best, value);
            }
        }
        return best;
    }
}
