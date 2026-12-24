/**
 * @param {number[]} nums
 * @return {number}
 */
function minMoves2(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    const middle = Math.floor(ordered.length / 2);
    const target = ordered[middle]; // as many positions before it as after, or one more before
    let total = 0;
    for (const x of ordered) {
        const walk = Math.abs(x - target);
        total += walk;
    }
    return total;
}
