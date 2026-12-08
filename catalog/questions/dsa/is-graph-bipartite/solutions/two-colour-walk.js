/**
 * @param {number[][]} graph
 * @return {boolean}
 */
function isBipartite(graph) {
    const n = graph.length;
    const colour = new Array(n).fill(-1);
    for (let start = 0; start < n; start++) {
        if (colour[start] !== -1) {
            continue;
        }
        // Each separate piece of the network starts with its own first colour.
        colour[start] = 0;
        const queue = [start];
        let head = 0;
        while (head < queue.length) {
            const u = queue[head++];
            for (const v of graph[u]) {
                if (colour[v] === -1) {
                    colour[v] = 1 - colour[u];
                    queue.push(v);
                } else if (colour[v] === colour[u]) {
                    return false;
                }
            }
        }
    }
    return true;
}
