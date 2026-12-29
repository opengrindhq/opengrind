/**
 * @param {number[]} nums
 * @param {number[]} target
 * @return {number}
 */
function minimumOperations(nums, target) {
    const n = nums.length;
    let total = 0;
    let prev = 0; // before the first entry nothing has to move
    for (let i = 0; i <= n; i++) {
        // How far this entry must move. Past the last entry nothing has to move, so the need is zero again.
        const need = i < n ? target[i] - nums[i] : 0;
        const change = Math.abs(need - prev);
        total += change;
        prev = need;
    }
    // One move takes at most two off the total, and there is always a move that takes two.
    return total / 2;
}
