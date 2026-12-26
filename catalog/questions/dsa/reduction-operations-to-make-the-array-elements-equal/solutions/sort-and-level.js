/**
 * @param {number[]} nums
 * @return {number}
 */
function reductionOperations(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    // A number makes one move for each different value below it, and that count is its level.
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
