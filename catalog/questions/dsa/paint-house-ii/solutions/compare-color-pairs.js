/**
 * @param {number[][]} costs
 * @return {number}
 */
function minPaintCost(costs) {
    const k = costs[0].length;
    let totals = new Array(k).fill(0);  // the least total so far, for each color of the last house painted
    for (const row of costs) {
        const newTotals = [];
        for (let color = 0; color < k; color++) {
            // Each color looks at every other color of the house before.
            let smallest = Infinity;
            for (let other = 0; other < k; other++)
                if (other !== color) smallest = Math.min(smallest, totals[other]);
            const total = row[color] + smallest;
            newTotals.push(total);
        }
        totals = newTotals;
    }
    const cheapest = Math.min(...totals);
    return cheapest;
}
