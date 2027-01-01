class Solution {
    public int maximumStrongPairXor(int[] nums) {
        int best = 0;
        for (int i = 0; i < nums.length; i++) {
            for (int j = 0; j < nums.length; j++) {
                int x = nums[i], y = nums[j];
                int gap = Math.abs(x - y);
                int smaller = Math.min(x, y);
                int value = x ^ y;
                if (gap <= smaller) {
                    best = Math.max(best, value);
                }
            }
        }
        return best;
    }
}
