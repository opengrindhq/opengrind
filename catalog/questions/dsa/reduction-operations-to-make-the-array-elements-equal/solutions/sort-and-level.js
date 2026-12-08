/**
 * @param {number[]} nums
 * @return {number}
 */
function reductionOperations(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    // Each value must step down through every distinct value below it, one level at a time.
    let level = 0;
    let moves = 0;
    for (let i = 1; i < ordered.length; i++) {
        if (ordered[i] !== ordered[i - 1]) {
            level++;
        }
        moves += level;
    }
    return moves;
}
