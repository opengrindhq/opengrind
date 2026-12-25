/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function countCompleteComponents(n, edges) {
    const parent = Array.from({ length: n }, (_, v) => v);
    const groupSize = new Array(n).fill(1);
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
            if (groupSize[ra] < groupSize[rb]) [ra, rb] = [rb, ra];
            parent[rb] = ra;
            groupSize[ra] += groupSize[rb];
        }
    }
    const linkCount = new Array(n).fill(0);
    for (const [a] of edges) {
        const root = find(a);
        linkCount[root]++;
    }
    let complete = 0;
    for (let v = 0; v < n; v++) {
        if (find(v) === v) {
            const k = groupSize[v];
            const pairs = (k * (k - 1)) / 2;
            if (linkCount[v] === pairs) complete++;
        }
    }
    return complete;
}
