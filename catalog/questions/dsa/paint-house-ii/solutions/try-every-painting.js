/**
 * @param {number[][]} costs
 * @return {number}
 */
function minPaintCost(costs) {
    const k = costs[0].length;
    const last = costs.length - 1;

    // The least cost of this house and every one after it, when the house before has color `before`.
    function cheapestFrom(house, before) {
        let answer = Infinity;
        for (let color = 0; color < k; color++) {
            if (color === before) continue;
            const rest = house < last ? cheapestFrom(house + 1, color) : 0;
            answer = Math.min(answer, costs[house][color] + rest);
        }
        return answer;
    }

    return cheapestFrom(0, -1);  // nothing stands before the first house
}
