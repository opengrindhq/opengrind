class Solution {
    public int minXor(int[] nums) {
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < nums.length - 1; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                int value = nums[i] ^ nums[j];
                if (value < best) {
                    best = value;
                }
            }
        }
        return best;
    }
}
