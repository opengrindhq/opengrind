function price(machine, stock, cost, count) {
    let total = 0;
    for (let j = 0; j < machine.length; j++) {
        const missing = count * machine[j] - stock[j];
        if (missing > 0) total += missing * cost[j];
    }
    return total;
}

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
    const limit = Math.max(...stock) + budget + 1;
    let best = 0;
    for (let i = 0; i < k; i++) {
        let low = 0, high = limit;
        while (high - low > 1) {
            const mid = Math.floor((low + high) / 2);
            const total = price(composition[i], stock, cost, mid);
            if (total <= budget) low = mid;
            else high = mid;
        }
        const makes = low;
        best = Math.max(best, makes);
    }
    return best;
}
