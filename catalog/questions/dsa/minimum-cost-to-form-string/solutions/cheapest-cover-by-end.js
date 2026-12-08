/**
 * @param {string[]} parts
 * @param {number[]} costs
 * @param {string} target
 * @return {number}
 */
function minCostToForm(parts, costs, target) {
    const n = target.length;
    const best = new Array(n + 1).fill(Infinity);
    best[0] = 0;
    for (let end = 1; end <= n; end++) {
        for (let k = 0; k < parts.length; k++) {
            const start = end - parts[k].length;
            if (start < 0 || !target.startsWith(parts[k], start)) continue;
            let cheapest = Infinity;
            for (let q = start; q < end; q++) cheapest = Math.min(cheapest, best[q]);
            if (cheapest + costs[k] < best[end]) best[end] = cheapest + costs[k];
        }
    }
    return best[n] === Infinity ? -1 : best[n];
}
