/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function shortestDistances(n, edges) {
    const neighbors = Array.from({ length: n }, () => []);
    for (const [u, v] of edges) {
        neighbors[u].push(v);
        neighbors[v].push(u);
    }
    const dist = new Array(n).fill(-1);
    dist[0] = 0;
    const queue = [0];
    for (let head = 0; head < queue.length; head++) {
        const node = queue[head];
        for (const nxt of neighbors[node]) {
            if (dist[nxt] === -1) {
                dist[nxt] = dist[node] + 1;
                queue.push(nxt);
            }
        }
    }
    return dist;
}
