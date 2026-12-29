/**
 * @param {string[]} parts
 * @param {number[]} costs
 * @param {string} target
 * @return {number}
 */
function minCostToForm(parts, costs, target) {
    const n = target.length;
    const best = new Array(n + 1).fill(Infinity);  // best[i]: the least cost to cover the first i letters
    best[0] = 0;
    for (let end = 1; end <= n; end++) {
        for (let k = 0; k < parts.length; k++) {
            const start = end - parts[k].length;
            if (start < 0 || !target.startsWith(parts[k], start)) continue;
            // The cover before this part may stop anywhere from start to end - 1. Take the cheapest.
            let reach = start;
            for (let q = start + 1; q < end; q++) {
                if (best[q] < best[reach]) reach = q;
            }
            const cheapest = best[reach];
            const total = cheapest + costs[k];
            best[end] = Math.min(best[end], total);
        }
    }
    return best[n] === Infinity ? -1 : best[n];
}
