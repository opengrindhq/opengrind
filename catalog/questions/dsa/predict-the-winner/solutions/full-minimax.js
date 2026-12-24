/**
 * @param {number[]} nums
 * @return {boolean}
 */
function predictTheWinner(nums) {
    // How far ahead the player to move can finish on nums[left..right], trying every line of play.
    function lead(left, right) {
        if (left === right) return nums[left];
        const afterLeft = lead(left + 1, right); // the other player's lead once the left end is gone
        const takeLeft = nums[left] - afterLeft;
        const afterRight = lead(left, right - 1);
        const takeRight = nums[right] - afterRight;
        const best = Math.max(takeLeft, takeRight);
        return best;
    }

    return lead(0, nums.length - 1) >= 0;
}
