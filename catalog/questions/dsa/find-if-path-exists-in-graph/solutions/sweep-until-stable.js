/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number} source
 * @param {number} destination
 * @return {boolean}
 */
function validPath(n, edges, source, destination) {
    const reached = new Array(n).fill(false);
    reached[source] = true;
    let changed = true;
    while (changed) {
        changed = false;
        for (const [u, v] of edges) {
            if (reached[u] !== reached[v]) {
                reached[u] = true;
                reached[v] = true;
                changed = true;
            }
        }
    }
    return reached[destination];
}
