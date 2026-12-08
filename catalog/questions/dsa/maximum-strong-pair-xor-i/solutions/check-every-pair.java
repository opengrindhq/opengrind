class Solution {
    public int maximumStrongPairXor(int[] nums) {
        int best = 0;
        for (int x : nums) {
            for (int y : nums) {
                if (Math.abs(x - y) <= Math.min(x, y)) {
                    best = Math.max(best, x ^ y);
                }
            }
        }
        return best;
    }
}
