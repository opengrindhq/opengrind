/**
 * @param {number[][]} edges1
 * @param {number[][]} edges2
 * @return {number}
 */
function minimumDiameterAfterMerge(edges1, edges2) {
    const d1 = diameter(edges1), d2 = diameter(edges2);
    return Math.max(d1, d2, Math.floor((d1 + 1) / 2) + Math.floor((d2 + 1) / 2) + 1);
}

function diameter(edges) {
    const n = edges.length + 1;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const walk = (src) => {
        const dist = new Array(n).fill(-1);
        dist[src] = 0;
        const queue = [src];
        let head = 0, last = src;
        while (head < queue.length) {
            const u = queue[head++];
            last = u;
            for (const v of adj[u]) {
                if (dist[v] < 0) {
                    dist[v] = dist[u] + 1;
                    queue.push(v);
                }
            }
        }
        return [last, dist[last]];
    };
    const [a] = walk(0);
    return walk(a)[1];
}
