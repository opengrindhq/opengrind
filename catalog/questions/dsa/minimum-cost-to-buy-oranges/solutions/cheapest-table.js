/**
 * @param {number[]} cost
 * @param {number} w
 * @return {number}
 */
function minOrangeCost(cost, w) {
    const INF = 1e15;
    const best = new Array(w + 1).fill(INF);
    best[0] = 0;
    for (let x = 1; x <= w; x++) {
        for (let i = 0; i < cost.length; i++) {
            const size = i + 1;
            if (cost[i] === -1 || size > x) continue;
            best[x] = Math.min(best[x], best[x - size] + cost[i]);
        }
    }
    return best[w] >= INF ? -1 : best[w];
}
