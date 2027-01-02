/**
 * @param {number} n
 * @param {number[]} cost
 * @return {number}
 */
function minIncrements(n, cost) {
    // Node i is cost[i - 1]; a 1-indexed copy keeps the children of node i at 2 * i and 2 * i + 1.
    const c = [0, ...cost];
    let total = 0;
    for (let i = Math.floor(n / 2); i >= 1; i--) {
        const left = c[2 * i], right = c[2 * i + 1];
        const gap = Math.abs(left - right);
        total += gap;
        c[i] += Math.max(left, right);
    }
    return total;
}
