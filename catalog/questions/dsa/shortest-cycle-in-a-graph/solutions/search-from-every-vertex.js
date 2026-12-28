/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function findShortestCycle(n, edges) {
    const adjacency = Array.from({ length: n }, () => []);
    for (const [u, v] of edges) {
        adjacency[u].push(v);
        adjacency[v].push(u);
    }
    let best = Infinity;
    for (let source = 0; source < n; source++) {
        const distance = new Array(n).fill(-1);
        const cameFrom = new Array(n).fill(-1);
        distance[source] = 0;
        let shortest = Infinity; // the smallest length this start measures
        const queue = [source];
        for (let head = 0; head < queue.length; head++) {
            const u = queue[head];
            for (const v of adjacency[u]) {
                if (distance[v] === -1) {
                    distance[v] = distance[u] + 1;
                    cameFrom[v] = u;
                    queue.push(v);
                } else if (v !== cameFrom[u]) {
                    // Two routes from the source meet at this edge, so together they close a cycle.
                    const length = distance[u] + distance[v] + 1;
                    shortest = Math.min(shortest, length);
                }
            }
        }
        best = Math.min(best, shortest);
    }
    return best === Infinity ? -1 : best;
}
