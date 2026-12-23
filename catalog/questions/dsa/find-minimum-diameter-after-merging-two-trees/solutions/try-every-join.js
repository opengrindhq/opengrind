/**
 * @param {number[][]} edges1
 * @param {number[][]} edges2
 * @return {number}
 */
function minimumDiameterAfterMerge(edges1, edges2) {
    const n = edges1.length + 1;
    const m = edges2.length + 1;
    const shifted = edges2.map(([a, b]) => [a + n, b + n]);
    let best = n + m; // longer than any path in the joined tree
    for (let u = 0; u < n; u++) {
        for (let v = 0; v < m; v++) {
            const merged = [...edges1, ...shifted, [u, n + v]];
            const d = diameter(merged);
            best = Math.min(best, d);
        }
    }
    return best;
}

function neighbours(edges) {
    const adj = Array.from({ length: edges.length + 1 }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    return adj;
}

// A farthest node from src, and its distance.
function farthest(adj, src) {
    const dist = new Array(adj.length).fill(-1);
    dist[src] = 0;
    const order = [src];
    for (const u of order) {
        for (const v of adj[u]) {
            if (dist[v] < 0) {
                dist[v] = dist[u] + 1;
                order.push(v);
            }
        }
    }
    const far = order[order.length - 1]; // nodes join nearest first, so the last one is a farthest
    return [far, dist[far]];
}

function diameter(edges) {
    const adj = neighbours(edges);
    const [end] = farthest(adj, 0);
    return farthest(adj, end)[1];
}
