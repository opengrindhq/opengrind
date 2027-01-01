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
        // Every star at c: how many neighbours it takes and its sum. The first takes none.
        const stars = [{ taken: 0, total: vals[c] }];
        for (const v of around[c]) {
            const size = stars.length;
            for (let i = 0; i < size; i++) {
                const { taken, total } = stars[i];
                if (taken < k) stars.push({ taken: taken + 1, total: total + v });
            }
        }
        for (const star of stars) best = Math.max(best, star.total);
    }
    return best;
}
