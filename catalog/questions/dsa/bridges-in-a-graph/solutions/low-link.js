/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[][]}
 */
function findBridges(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    edges.forEach(([a, b], i) => {
        adj[a].push([b, i]);
        adj[b].push([a, i]);
    });
    const tin = new Array(n).fill(-1);
    const low = new Array(n).fill(-1);
    const found = [];
    let timer = 0;

    function visit(v, parentEdge) {
        let reach = timer++; // the smallest number this part can get back to
        tin[v] = low[v] = reach;
        for (const [to, idx] of adj[v]) {
            if (idx === parentEdge) continue;
            if (tin[to] !== -1) {
                low[v] = reach = Math.min(reach, tin[to]);
            } else {
                visit(to, idx);
                low[v] = reach = Math.min(reach, low[to]);
                if (low[to] > tin[v]) found.push([Math.min(v, to), Math.max(v, to)]);
            }
        }
    }

    visit(0, -1);
    found.sort((x, y) => x[0] - y[0] || x[1] - y[1]);
    return found;
}
