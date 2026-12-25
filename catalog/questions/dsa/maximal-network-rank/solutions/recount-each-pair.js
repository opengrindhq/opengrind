/**
 * @param {number} n
 * @param {number[][]} roads
 * @return {number}
 */
function maximalNetworkRank(n, roads) {
    let best = 0;
    for (let x = 0; x < n; x++) {
        for (let y = x + 1; y < n; y++) {
            // Read the whole road list again. A road that touches both cities is still one road.
            let rank = 0;
            for (const [a, b] of roads) {
                if (a === x || a === y || b === x || b === y) rank++;
            }
            best = Math.max(best, rank);
        }
    }
    return best;
}
