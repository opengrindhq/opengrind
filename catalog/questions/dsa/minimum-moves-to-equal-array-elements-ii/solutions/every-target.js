/**
 * @param {number[]} nums
 * @return {number}
 */
function minMoves2(nums) {
    let best = Infinity;
    // One of the numbers in the list is always a best target, so try each one.
    for (const target of nums) {
        let total = 0;
        for (const x of nums) {
            const walk = Math.abs(x - target);
            total += walk;
        }
        best = Math.min(best, total);
    }
    return best;
}
