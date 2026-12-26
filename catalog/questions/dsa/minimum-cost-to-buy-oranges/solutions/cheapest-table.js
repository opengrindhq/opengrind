/**
 * @param {number[]} cost
 * @param {number} w
 * @return {number}
 */
function minOrangeCost(cost, w) {
    const INF = 1e15;  // no way to buy this weight found
    const best = new Array(w + 1).fill(INF);
    best[0] = 0;  // best[x] is the lowest price for exactly x kg
    for (let x = 1; x <= w; x++) {
        for (let i = 0; i < cost.length; i++) {
            const size = i + 1;
            const price = cost[i];
            if (price === -1 || size > x) continue;
            const rest = x - size;  // smaller than x, so best[rest] is final
            const total = best[rest] + price;
            best[x] = Math.min(best[x], total);
        }
    }
    return best[w] >= INF ? -1 : best[w];
}
