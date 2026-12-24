class Solution {
    public boolean predictTheWinner(int[] nums) {
        int n = nums.length;
        // best[left] is how far ahead the player to move can finish on nums[left..left + length - 1].
        long[] best = new long[n];
        for (int i = 0; i < n; i++) {
            best[i] = nums[i];
        }
        for (int length = 2; length <= n; length++) {
            for (int left = 0; left + length <= n; left++) {
                int right = left + length - 1;
                // Both reads are stretches one number shorter, where the other player moves first.
                long afterLeft = best[left + 1];
                long afterRight = best[left];
                long takeLeft = nums[left] - afterLeft;
                long takeRight = nums[right] - afterRight;
                best[left] = Math.max(takeLeft, takeRight);
            }
        }
        return best[0] >= 0;
    }
}
