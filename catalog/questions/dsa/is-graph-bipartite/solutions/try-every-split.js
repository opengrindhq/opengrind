/**
 * @param {number[][]} graph
 * @return {boolean}
 */
function isBipartite(graph) {
    const n = graph.length;
    const splits = 1n << BigInt(n);
    // Bit i of the mask says which group node i is in; try every assignment of the groups.
    for (let mask = 0n; mask < splits; mask++) {
        const group = [];
        for (let i = 0; i < n; i++) {
            group.push(Number((mask >> BigInt(i)) & 1n));
        }
        // The first link found with both ends in one group, if there is one.
        let clash = null;
        for (let u = 0; u < n && clash === null; u++) {
            for (const v of graph[u]) {
                if (group[u] === group[v]) {
                    clash = [u, v];
                    break;
                }
            }
        }
        if (clash === null) {
            return true;
        }
    }
    return false;
}
