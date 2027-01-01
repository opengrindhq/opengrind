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
        // Only positive neighbours can raise the sum, and a star takes the largest of them.
        const positive = around[c].filter((v) => v > 0).sort((x, y) => y - x);
        const taken = positive.slice(0, k);
        let total = vals[c];
        for (const v of taken) total += v;
        best = Math.max(best, total);
    }
    return best;
}
