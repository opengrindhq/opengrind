/**
 * @param {number} n
 * @param {number[][]} flights
 * @param {number} src
 * @param {number} dst
 * @param {number} k
 * @return {number}
 */
function findCheapestPrice(n, flights, src, dst, k) {
    const graph = Array.from({ length: n }, () => []);
    for (const [a, b, price] of flights) graph[a].push([b, price]);

    const maxFlights = k + 1; // k stops on the way, then the flight that lands at dst
    const onPath = new Array(n).fill(false);
    onPath[src] = true;
    let best = null;

    function walk(node, cost, used) {
        if (node === dst) {
            if (best === null || cost < best) best = cost;
            return;
        }
        if (used === maxFlights) return;
        for (const [nxt, price] of graph[node]) {
            if (!onPath[nxt]) {
                onPath[nxt] = true;
                walk(nxt, cost + price, used + 1);
                onPath[nxt] = false;
            }
        }
    }

    walk(src, 0, 0);
    return best === null ? -1 : best;
}
