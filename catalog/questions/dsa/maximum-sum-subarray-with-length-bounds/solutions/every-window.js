/**
 * @param {number[]} profit
 * @param {number} low
 * @param {number} high
 * @return {number}
 */
function maxSumWithLengthBounds(profit, low, high) {
    const n = profit.length;
    let best = -Infinity;
    for (let start = 0; start < n; start++) {
        for (let length = low; length <= high; length++) {
            if (start + length > n) break;
            let total = 0;
            for (let day = start; day < start + length; day++) total += profit[day];
            best = Math.max(best, total);
        }
    }
    return best;
}
