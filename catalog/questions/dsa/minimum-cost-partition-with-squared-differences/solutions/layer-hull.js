/**
 * @param {number[]} positions
 * @param {number[]} fees
 * @param {number} k
 * @return {number}
 */
function minPartitionCost(positions, fees, k) {
    const n = positions.length;
    const INF = 1e15;
    let prev = new Array(n + 1).fill(INF);
    prev[0] = 0;
    let best = INF;
    const layers = Math.min(k, n);
    // Lines have strictly decreasing slopes. Lines before `head` are never the minimum again.
    const slopes = new Array(n).fill(0);
    const icepts = new Array(n).fill(0);
    const useless = (m1, c1, m2, c2, m3, c3) => (c3 - c1) * (m1 - m2) <= (c2 - c1) * (m1 - m3);
    for (let g = 0; g < layers; g++) {
        const cur = new Array(n + 1).fill(INF);
        let size = 0, head = 0;
        for (let i = 1; i <= n; i++) {
            const s = i - 1;
            if (prev[s] < INF) {
                const slope = -2 * positions[s];
                const icept = prev[s] + fees[s] + positions[s] * positions[s];
                let keep = true;
                if (size > head && slopes[size - 1] === slope) {
                    if (icepts[size - 1] <= icept) keep = false;
                    else size--;
                }
                if (keep) {
                    while (size - head >= 2 &&
                           useless(slopes[size - 2], icepts[size - 2], slopes[size - 1], icepts[size - 1], slope, icept)) {
                        size--;
                    }
                    slopes[size] = slope;
                    icepts[size] = icept;
                    size++;
                }
            }
            if (size > head) {
                const x = positions[i - 1];
                while (size - head >= 2 &&
                       slopes[head + 1] * x + icepts[head + 1] <= slopes[head] * x + icepts[head]) {
                    head++;
                }
                cur[i] = slopes[head] * x + icepts[head] + x * x;
            }
        }
        prev = cur;
        best = Math.min(best, prev[n]);
    }
    return best;
}
