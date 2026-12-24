/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function sumOfDistancesInTree(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const answer = [];
    for (let start = 0; start < n; start++) {
        const dist = new Array(n).fill(-1);
        dist[start] = 0;
        const queue = [start];
        let total = 0;
        // The loop also reaches the nodes added while it runs, so the list serves as the queue.
        for (const u of queue) {
            total += dist[u];
            for (const v of adj[u]) {
                if (dist[v] < 0) {
                    dist[v] = dist[u] + 1;
                    queue.push(v);
                }
            }
        }
        answer.push(total);
    }
    return answer;
}
