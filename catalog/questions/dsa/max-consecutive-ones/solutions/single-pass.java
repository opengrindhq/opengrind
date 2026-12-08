class Solution {
    public int findMaxConsecutiveOnes(int[] nums) {
        int best = 0, run = 0;
        for (int value : nums) {
            if (value == 1) {
                run++;
                best = Math.max(best, run);
            } else {
                run = 0;
            }
        }
        return best;
    }
}
