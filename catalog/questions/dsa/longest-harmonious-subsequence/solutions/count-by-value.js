/**
 * @param {number[]} nums
 * @return {number}
 */
function findLHS(nums) {
    const counts = new Map();
    for (const x of nums) {
        counts.set(x, (counts.get(x) || 0) + 1);
    }
    let best = 0;
    for (const [x, c] of counts) {
        if (counts.has(x + 1)) {
            best = Math.max(best, c + counts.get(x + 1));
        }
    }
    return best;
}
