class Solution {
    public boolean predictTheWinner(int[] nums) {
        return lead(nums, 0, nums.length - 1) >= 0;
    }

    // How far ahead the player to move can finish on nums[left..right], trying every line of play.
    private int lead(int[] nums, int left, int right) {
        if (left == right) return nums[left];
        int afterLeft = lead(nums, left + 1, right); // the other player's lead once the left end is gone
        int takeLeft = nums[left] - afterLeft;
        int afterRight = lead(nums, left, right - 1);
        int takeRight = nums[right] - afterRight;
        int best = Math.max(takeLeft, takeRight);
        return best;
    }
}
