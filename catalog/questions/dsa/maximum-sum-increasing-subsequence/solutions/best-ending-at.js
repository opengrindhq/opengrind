/**
 * @param {number[]} weights
 * @return {number}
 */
function maxWeight(weights) {
    const n = weights.length;
    const best = weights.slice();
    for (let i = 0; i < n; i++)
        for (let j = 0; j < i; j++)
            if (weights[j] < weights[i])
                best[i] = Math.max(best[i], best[j] + weights[i]);
    return best.reduce((a, b) => Math.max(a, b), 0);
}
