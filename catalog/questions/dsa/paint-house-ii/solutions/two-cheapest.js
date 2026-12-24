/**
 * @param {number[][]} costs
 * @return {number}
 */
function minPaintCost(costs) {
    const k = costs[0].length;
    // The house before: its cheapest total, that total's color, and the cheapest total in any other color.
    let low = 0, lowColor = -1, second = 0;
    for (const row of costs) {
        const totals = row.map((cost, color) => cost + (color === lowColor ? second : low));
        lowColor = 0;
        for (let color = 1; color < k; color++) if (totals[color] < totals[lowColor]) lowColor = color;
        low = totals[lowColor];
        let secondColor = lowColor === 0 ? 1 : 0;
        for (let color = 0; color < k; color++)
            if (color !== lowColor && totals[color] < totals[secondColor]) secondColor = color;
        second = totals[secondColor];
    }
    return low;
}
