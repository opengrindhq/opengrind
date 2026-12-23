/**
 * @param {number[][]} edges1
 * @param {number[][]} edges2
 * @return {number}
 */
function minimumDiameterAfterMerge(edges1, edges2) {
    const d1 = diameter(edges1);
    const d2 = diameter(edges2);
    const reach1 = Math.min(...reaches(edges1));
    const reach2 = Math.min(...reaches(edges2));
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
    return [far, dist[far]];
}

function diameter(edges) {
    const adj = neighbours(edges);
    const [end] = farthest(adj, 0);
    return farthest(adj, end)[1];
}

// For each node, how far its farthest node is.
function reaches(edges) {
    const adj = neighbours(edges);
    const result = [];
    for (let src = 0; src < adj.length; src++) {
        const reach = farthest(adj, src)[1];
        result.push(reach);
    }
    return result;
}
