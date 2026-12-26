class Solution {
    public int[] getMaximumXor(int[] nums, int maximumBit) {
        int limit = 1 << maximumBit;
        int current = 0;
        for (int x : nums) current ^= x;
        int n = nums.length;
        int[] answers = new int[n];
        for (int i = 0; i < n; i++) {
            int best = 0;
            for (int k = 1; k < limit; k++) {
                if ((current ^ k) > (current ^ best)) best = k;
            }
            answers[i] = best;
            current ^= nums[n - 1 - i];
        }
        return answers;
    }
}
