/**
 * @param {number[][]} edges1
 * @param {number[][]} edges2
 * @param {number} k
 * @return {number[]}
 */
function maxTargetNodes(edges1, edges2, k) {
    const first = reachCounts(edges1, k);
    let best = 0;
    if (k > 0) {
        best = Math.max(...reachCounts(edges2, k - 1));
    }
    return first.map((count) => count + best);
}

function reachCounts(edges, limit) {
    const size = edges.length + 1;
    const graph = Array.from({length: size}, () => []);
    for (const [a, b] of edges) {
        graph[a].push(b);
        graph[b].push(a);
    }
    const counts = new Array(size).fill(0);
    for (let source = 0; source < size; source++) {
        const dist = new Array(size).fill(-1);
        const order = [source];
        dist[source] = 0;
        for (let head = 0; head < order.length; head++) {
            const node = order[head];
            if (dist[node] === limit) {
                continue;
            }
            for (const nxt of graph[node]) {
                if (dist[nxt] < 0) {
                    dist[nxt] = dist[node] + 1;
                    order.push(nxt);
                }
            }
        }
        counts[source] = order.length;
    }
    return counts;
}
