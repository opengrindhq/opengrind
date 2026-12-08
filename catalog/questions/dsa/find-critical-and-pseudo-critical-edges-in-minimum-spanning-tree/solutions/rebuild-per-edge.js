/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[][]}
 */
function findCriticalAndPseudoCriticalEdges(n, edges) {
    const order = edges.map((_, i) => i).sort((x, y) => edges[x][2] - edges[y][2]);

    // Total weight of a spanning tree that leaves out `skip`, and that starts with `first` if given.
    const cheapest = (skip, first) => {
        const parent = Array.from({ length: n }, (_, i) => i);
        const find = (x) => {
            while (parent[x] !== x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        let total = 0, used = 0;
        if (first >= 0) {
            parent[find(edges[first][0])] = find(edges[first][1]);
            total += edges[first][2];
            used++;
        }
        for (const i of order) {
            if (i === skip || i === first) continue;
            const ra = find(edges[i][0]), rb = find(edges[i][1]);
            if (ra !== rb) {
                parent[ra] = rb;
                total += edges[i][2];
                used++;
            }
        }
        return used === n - 1 ? total : Infinity;
    };

    const base = cheapest(-1, -1);
    const critical = [], pseudo = [];
    for (let i = 0; i < edges.length; i++) {
        if (cheapest(i, -1) > base) critical.push(i);
        else if (cheapest(-1, i) === base) pseudo.push(i);
    }
    return [critical, pseudo];
}
