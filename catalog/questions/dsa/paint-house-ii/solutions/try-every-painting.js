/**
 * @param {number[][]} costs
 * @return {number}
 */
function minPaintCost(costs) {
    const k = costs[0].length;
    const last = costs.length - 1;

    // The least cost of this house and every one after it, when the house before has color `before`.
    function cheapestFrom(house, before) {
        let best = Infinity;
        if (house === last) {
            for (let color = 0; color < k; color++)
                if (color !== before) best = Math.min(best, costs[house][color]);
            return best;
        }
        for (let color = 0; color < k; color++) {
            if (color === before) continue;
            const rest = cheapestFrom(house + 1, color);
            const total = costs[house][color] + rest;
            best = Math.min(best, total);
        }
        return best;
    }

    const answer = cheapestFrom(0, -1);  // nothing stands before the first house
    return answer;
}
