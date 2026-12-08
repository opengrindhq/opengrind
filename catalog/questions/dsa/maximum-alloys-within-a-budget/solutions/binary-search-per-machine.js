/**
 * @param {number} n
 * @param {number} k
 * @param {number} budget
 * @param {number[][]} composition
 * @param {number[]} stock
 * @param {number[]} cost
 * @return {number}
 */
function maxNumberOfAlloys(n, k, budget, composition, stock, cost) {
    const affordable = (machine, count) => {
        let total = 0;
        for (let j = 0; j < machine.length; j++) {
            const missing = count * machine[j] - stock[j];
            if (missing > 0) {
                total += missing * cost[j];
                if (total > budget) return false;
            }
        }
        return true;
    };

    const top = Math.max(...stock);
    let best = 0;
    for (const machine of composition) {
        let low = 0, high = top + budget + 1;
        while (high - low > 1) {
            const mid = Math.floor((low + high) / 2);
            if (affordable(machine, mid)) low = mid;
            else high = mid;
        }
        best = Math.max(best, low);
    }
    return best;
}
