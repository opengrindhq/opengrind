class Solution {
    public int[] getMaximumXor(int[] nums, int maximumBit) {
        int mask = (1 << maximumBit) - 1;
        int current = 0;
        for (int x : nums) current ^= x;
        int n = nums.length;
        int[] answers = new int[n];
        for (int i = 0; i < n; i++) {
            int best = current ^ mask;
            answers[i] = best;
            current ^= nums[n - 1 - i];
        }
        return answers;
    }
}
