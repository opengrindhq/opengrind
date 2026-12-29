/**
 * @param {number[]} prices
 * @param {number[]} budgets
 * @return {number[]}
 */
function assignTickets(prices, budgets) {
    const remaining = [...prices];
    const result = [];
    for (const budget of budgets) {
        let best = -1;
        let bestIndex = -1;
        for (let i = 0; i < remaining.length; i++) {
            const price = remaining[i];
            if (price <= budget && price > best) {
                best = price;
                bestIndex = i;
            }
        }
        result.push(best);  // still -1 when no unsold ticket fits
        if (bestIndex !== -1) remaining.splice(bestIndex, 1);
    }
    return result;
}
