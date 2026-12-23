/**
 * @param {number} n
 * @param {number[][]} flights
 * @param {number} src
 * @param {number} dst
 * @param {number} k
 * @return {number}
 */
function findCheapestPrice(n, flights, src, dst, k) {
    const cost = new Array(n).fill(Infinity);
    cost[src] = 0;
    // After round j, cost[c] is the cheapest trip to c using at most j flights.
    for (let round = 0; round <= k; round++) {
        const before = cost.slice();
        for (const [a, b, price] of flights) {
            const total = before[a] + price;
            if (total < cost[b]) {
                cost[b] = total;
            }
        }
    }
    return cost[dst] === Infinity ? -1 : cost[dst];
}
