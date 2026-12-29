/**
 * @param {number[]} positions
 * @param {number[]} fees
 * @param {number} k
 * @return {number}
 */
function minPartitionCost(positions, fees, k) {
    const n = positions.length;
    let prev = new Array(n + 1).fill(Infinity); // prev[i]: cheapest split of the first i indexes into the groups so far
    prev[0] = 0;
    let best = Infinity;
    let start = 0; // where the cheapest last group begins
    for (let g = 0; g < Math.min(k, n); g++) {
        const cur = new Array(n + 1).fill(Infinity);
        for (let i = 1; i <= n; i++) {
            for (let s = 0; s < i; s++) {
                if (prev[s] < Infinity) {
                    const gap = positions[i - 1] - positions[s];
                    const cost = prev[s] + gap * gap + fees[s];
                    if (cost < cur[i]) {
                        cur[i] = cost;
                        start = s;
                    }
                }
            }
        }
        prev = cur;
        best = Math.min(best, prev[n]);
    }
    return best;
}
