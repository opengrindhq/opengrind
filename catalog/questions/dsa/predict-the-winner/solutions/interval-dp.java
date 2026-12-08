class Solution {
    public boolean predictTheWinner(int[] nums) {
        int n = nums.length;
        // best[left] is the most the player to move can get ahead on nums[left..left + length - 1].
        long[] best = new long[n];
        for (int i = 0; i < n; i++) {
            best[i] = nums[i];
        }
        for (int length = 2; length <= n; length++) {
            for (int left = 0; left + length <= n; left++) {
                int right = left + length - 1;
                // Take an end; the opponent then plays on the rest, so subtract their best lead there.
                best[left] = Math.max(nums[left] - best[left + 1], nums[right] - best[left]);
            }
        }
        return best[0] >= 0;
    }
}
