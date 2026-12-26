/**
 * @param {number[]} houses
 * @param {number[][]} cost
 * @param {number} m
 * @param {number} n
 * @param {number} target
 * @return {number}
 */
function minCost(houses, cost, m, n, target) {
    let best = Infinity;

    // Houses 0 to i - 1 are done: the last one has colour `previous`, and they make `count` neighborhoods for `total`.
    const walk = (i, previous, count, total) => {
        if (i === m) {
            if (count === target) best = Math.min(best, total);
            return;
        }
        for (let colour = 1; colour <= n; colour++) {
            if (houses[i] !== 0 && houses[i] !== colour) continue;  // already painted another colour
            const paid = houses[i] === 0 ? cost[i][colour - 1] : 0;
            walk(i + 1, colour, count + (colour !== previous ? 1 : 0), total + paid);
        }
    };

    walk(0, 0, 0, 0);
    return best === Infinity ? -1 : best;
}
