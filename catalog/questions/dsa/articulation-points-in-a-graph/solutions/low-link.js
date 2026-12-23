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
    const low = new Array(n).fill(-1);
    const isCut = new Array(n).fill(false);
    let timer = 0;

    function visit(v, parentEdge, isRoot) {
        let reach = timer++; // the smallest number this part can get back to
        tin[v] = low[v] = reach;
        let children = 0;
        for (const [to, idx] of adj[v]) {
            if (idx === parentEdge) continue;
            if (tin[to] !== -1) {
                low[v] = reach = Math.min(reach, tin[to]);
            } else {
                children++;
                visit(to, idx, false);
                if (!isRoot && low[to] >= tin[v]) isCut[v] = true;
                low[v] = reach = Math.min(reach, low[to]);
            }
        }
        if (isRoot) isCut[v] = children >= 2;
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
