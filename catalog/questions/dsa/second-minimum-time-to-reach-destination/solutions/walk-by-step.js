/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number} time
 * @param {number} change
 * @return {number}
 */
function secondMinimum(n, edges, time, change) {
    const adj = Array.from({ length: n + 1 }, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    // Intersections reachable with exactly k roads, for k = 0, 1, 2, ... until two road counts reach n.
    let reachable = new Set([1]);
    const counts = [];
    let k = 0;
    while (counts.length < 2) {
        if (reachable.has(n)) counts.push(k);
        const next = new Set();
        for (const u of reachable) {
            for (const v of adj[u]) next.add(v);
        }
        reachable = next;
        k++;
    }
    // The lights depend only on how many roads have been crossed, so walk that many roads.
    let t = 0;
    for (let road = 1; road <= counts[1]; road++) {
        const phase = Math.floor(t / change);
        const leave = phase % 2 === 0 ? t : (phase + 1) * change; // an odd phase is red: wait for green
        t = leave + time;
    }
    return t;
}
