/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function countCompleteComponents(n, edges) {
    const parent = Array.from({ length: n }, (_, v) => v);
    const compSize = new Array(n).fill(1);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    for (const [a, b] of edges) {
        let ra = find(a);
        let rb = find(b);
        if (ra !== rb) {
            if (compSize[ra] < compSize[rb]) [ra, rb] = [rb, ra];
            parent[rb] = ra;
            compSize[ra] += compSize[rb];
        }
    }
    const edgeTotal = new Array(n).fill(0);
    for (const [a] of edges) edgeTotal[find(a)]++;
    let complete = 0;
    for (let v = 0; v < n; v++) {
        if (find(v) === v) {
            const k = compSize[v];
            if (edgeTotal[v] === (k * (k - 1)) / 2) complete++;
        }
    }
    return complete;
}
