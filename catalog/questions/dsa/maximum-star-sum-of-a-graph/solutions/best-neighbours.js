/**
 * @param {number[]} vals
 * @param {number[][]} edges
 * @param {number} k
 * @return {number}
 */
function maxStarSum(vals, edges, k) {
    const around = vals.map(() => []);  // the values of each node's neighbours
    for (const [a, b] of edges) {
        around[a].push(vals[b]);
        around[b].push(vals[a]);
    }
    let best = -Infinity;
    for (let c = 0; c < vals.length; c++) {
        // Only positive neighbours raise the sum, and the largest ones come first.
        const positive = around[c].filter((v) => v > 0).sort((x, y) => y - x);
        let total = vals[c];
        for (let i = 0; i < Math.min(k, positive.length); i++) total += positive[i];
        best = Math.max(best, total);
    }
    return best;
}
