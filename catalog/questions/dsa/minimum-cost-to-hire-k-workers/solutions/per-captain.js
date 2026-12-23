/**
 * @param {number[]} quality
 * @param {number[]} wage
 * @param {number} k
 * @return {number}
 */
function mincostToHireWorkers(quality, wage, k) {
    const n = quality.length;
    const rates = quality.map((q, i) => wage[i] / q);  // the least each worker takes per unit of quality
    let best = Infinity;
    for (let i = 0; i < n; i++) {
        const rate = rates[i];  // worker i sets the rate for the whole group
        const allowed = quality.filter((_, j) => rates[j] <= rate).sort((a, b) => a - b);
        if (allowed.length < k) continue;
        const kept = allowed.slice(0, k);  // the k smallest qualities are the cheapest at this rate
        const total = kept.reduce((sum, q) => sum + q, 0);
        const cost = rate * total;
        best = Math.min(best, cost);
    }
    return best;
}
