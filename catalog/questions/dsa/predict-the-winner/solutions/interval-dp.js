/**
 * @param {number[]} nums
 * @return {boolean}
 */
function predictTheWinner(nums) {
    const n = nums.length;
    // best[left] is the most the player to move can get ahead on nums[left..left + length - 1].
    const best = nums.slice();
    for (let length = 2; length <= n; length++) {
        for (let left = 0; left + length <= n; left++) {
            const right = left + length - 1;
            // Take an end; the opponent then plays on the rest, so subtract their best lead there.
            best[left] = Math.max(nums[left] - best[left + 1], nums[right] - best[left]);
        }
    }
    return best[0] >= 0;
}
