/**
 * @param {number[]} capacities
 * @param {number} deploymentSize
 * @param {number} budget
 * @return {number}
 */
function costTo(x, mask) {
    if ((x & mask) === mask) return 0;
    for (let p = 0; p < 31; p++) {
        if ((x >> p) & 1) continue;
        const high = mask >> (p + 1);
        if (((x >> (p + 1)) & high) !== high) continue;
        const y = ((x >> (p + 1)) << (p + 1)) | (1 << p) | (mask & ((1 << p) - 1));
        return y - x;
    }
    return 0;
}

function maxBudgetedAnd(capacities, deploymentSize, budget) {
    let answer = 0;
    for (let bit = 30; bit >= 0; bit--) {
        const candidate = answer | (1 << bit);
        const costs = capacities.map((x) => costTo(x, candidate)).sort((a, b) => a - b);
        let total = 0;
        for (let i = 0; i < deploymentSize; i++) total += costs[i];
        if (total <= budget) answer = candidate;
    }
    return answer;
}
