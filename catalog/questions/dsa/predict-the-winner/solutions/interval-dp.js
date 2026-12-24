/**
 * @param {number[]} nums
 * @return {boolean}
 */
function predictTheWinner(nums) {
    const n = nums.length;
    // best[left] is how far ahead the player to move can finish on nums[left..left + length - 1].
    const best = nums.slice();
    for (let length = 2; length <= n; length++) {
        for (let left = 0; left + length <= n; left++) {
            const right = left + length - 1;
            // Both reads are stretches one number shorter, where the other player moves first.
            const afterLeft = best[left + 1];
            const afterRight = best[left];
            const takeLeft = nums[left] - afterLeft;
            const takeRight = nums[right] - afterRight;
            best[left] = Math.max(takeLeft, takeRight);
        }
    }
    return best[0] >= 0;
}
