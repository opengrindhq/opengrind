/**
 * @param {number[]} profit
 * @param {number} low
 * @param {number} high
 * @return {number}
 */
function maxSumWithLengthBounds(profit, low, high) {
    const n = profit.length;
    const prefix = new Array(n + 1).fill(0);  // prefix[k]: the total of the first k days
    for (let k = 0; k < n; k++) prefix[k + 1] = prefix[k] + profit[k];
    let best = -Infinity;
    for (let j = low; j <= n; j++) {
        const oldest = Math.max(0, j - high);
        for (let i = oldest; i <= j - low; i++) {
            const total = prefix[j] - prefix[i];
            best = Math.max(best, total);
        }
    }
    return best;
}
