/**
 * @param {number[][]} edges1
 * @param {number[][]} edges2
 * @return {number}
 */
function minimumDiameterAfterMerge(edges1, edges2) {
    const d1 = diameter(edges1);
    const d2 = diameter(edges2);
    // A centre of a tree is half its diameter, rounded up, from its farthest node.
    const reach1 = Math.floor((d1 + 1) / 2);
    const reach2 = Math.floor((d2 + 1) / 2);
    const across = reach1 + 1 + reach2;
    return Math.max(d1, d2, across);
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
    const away = dist[far];
    return [far, away];
}

function diameter(edges) {
    const adj = neighbours(edges);
    const [end] = farthest(adj, 0);
    return farthest(adj, end)[1];
}
