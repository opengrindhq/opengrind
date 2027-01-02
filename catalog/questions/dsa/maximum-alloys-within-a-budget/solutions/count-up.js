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
    let best = 0;
    for (let i = 0; i < k; i++) {
        let makes = 0;
        while (true) {
            const count = makes + 1;
            const total = price(composition[i], stock, cost, count);
            if (total > budget) break;
            makes = count;
        }
        best = Math.max(best, makes);
    }
    return best;
}
