/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function findArticulationPoints(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    edges.forEach(([a, b], i) => {
        adj[a].push([b, i]);
        adj[b].push([a, i]);
    });
    const tin = new Array(n).fill(-1);
    const low = new Array(n).fill(0);
    const isCut = new Array(n).fill(false);
    let timer = 0;

    function visit(v, parentEdge, isRoot) {
        tin[v] = low[v] = timer++;
        let children = 0;
        for (const [to, idx] of adj[v]) {
            if (idx === parentEdge) continue;
            if (tin[to] !== -1) {
                low[v] = Math.min(low[v], tin[to]);
            } else {
                children++;
                visit(to, idx, false);
                low[v] = Math.min(low[v], low[to]);
                if (!isRoot && low[to] >= tin[v]) isCut[v] = true;
            }
        }
        if (isRoot && children >= 2) isCut[v] = true;
    }

    for (let v = 0; v < n; v++) {
        if (tin[v] === -1) visit(v, -1, true);
    }
    const result = [];
    for (let v = 0; v < n; v++) {
        if (isCut[v]) result.push(v);
    }
    return result.length > 0 ? result : [-1];
}
