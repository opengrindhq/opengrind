/**
 * @param {number[]} nums
 * @return {number}
 */
function minIncrementForUnique(nums) {
    const values = [...nums].sort((a, b) => a - b);
    let moves = 0;
    let last = -1;
    for (const x of values) {
        // Take the lowest spot that is at least x and above the spot the previous value took.
        const slot = Math.max(x, last + 1);
        const distance = slot - x;
        moves += distance;
        last = slot;
    }
    return moves;
}
