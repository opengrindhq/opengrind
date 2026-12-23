/**
 * @param {number[][]} times
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function networkDelayTime(times, n, k) {
    const INF = Infinity;
    const adj = Array.from({ length: n + 1 }, () => []);
    for (const [u, v, w] of times) adj[u].push([v, w]);
    const best = new Array(n + 1).fill(INF);
    const done = new Array(n + 1).fill(false);
    best[k] = 0;
    for (let round = 0; round < n; round++) {
        // Settle the unsettled node with the smallest known time; no later link can make it smaller.
        let u = -1;
        for (let node = 1; node <= n; node++) {
            if (!done[node] && best[node] < INF && (u === -1 || best[node] < best[u])) u = node;
        }
        if (u === -1) break;
        done[u] = true;
        for (const [v, w] of adj[u]) {
            const arrival = best[u] + w;
            if (arrival < best[v]) best[v] = arrival;
        }
    }
    let worst = 0;
    for (let node = 1; node <= n; node++) worst = Math.max(worst, best[node]);
    return worst === INF ? -1 : worst;
}
