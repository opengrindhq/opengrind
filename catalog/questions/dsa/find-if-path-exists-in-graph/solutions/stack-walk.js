/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number} source
 * @param {number} destination
 * @return {boolean}
 */
function validPath(n, edges, source, destination) {
    const neighbours = Array.from({ length: n }, () => []);
    for (const [u, v] of edges) {
        neighbours[u].push(v);
        neighbours[v].push(u);
    }
    const seen = new Array(n).fill(false);
    seen[source] = true;
    const pending = [source];
    while (pending.length > 0) {
        const vertex = pending.pop();
        if (vertex === destination) {
            return true;
        }
        for (const next of neighbours[vertex]) {
            if (!seen[next]) {
                seen[next] = true;
                pending.push(next);
            }
        }
    }
    return false;
}
