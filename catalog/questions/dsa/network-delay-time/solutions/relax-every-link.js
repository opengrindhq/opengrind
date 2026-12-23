/**
 * @param {number[][]} times
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function networkDelayTime(times, n, k) {
    const INF = Infinity;
    const best = new Array(n + 1).fill(INF);
    best[k] = 0;
    // Some fastest route has at most n - 1 links, so n - 1 passes over every link are enough.
    for (let passes = 1; passes < n; passes++) {
        let changed = false;
        for (const [u, v, w] of times) {
            const arrival = best[u] + w;
            if (arrival < best[v]) {
                best[v] = arrival;
                changed = true;
            }
        }
        if (!changed) break;
    }
    const worst = Math.max(...best.slice(1));
    return worst === INF ? -1 : worst;
}
