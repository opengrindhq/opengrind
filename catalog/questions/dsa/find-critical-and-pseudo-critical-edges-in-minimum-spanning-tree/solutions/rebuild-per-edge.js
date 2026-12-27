/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[][]}
 */
function findCriticalAndPseudoCriticalEdges(n, edges) {
    const order = edges.map((_, i) => i).sort((x, y) => edges[x][2] - edges[y][2]);

    // The edges of a cheapest tree that leaves out `skip`, and that starts with `first` if given.
    const cheapest = (skip, first) => {
        const parent = Array.from({ length: n }, (_, i) => i);
        const find = (x) => {
            while (parent[x] !== x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        const kept = [];
        if (first >= 0) {
            parent[find(edges[first][0])] = find(edges[first][1]);
            kept.push(edges[first]);
        }
        for (const i of order) {
            if (i === skip || i === first) continue;
            const ra = find(edges[i][0]), rb = find(edges[i][1]);
            if (ra !== rb) {
                parent[ra] = rb;
                kept.push(edges[i]);
            }
        }
        return kept;
    };

    // Fewer than n - 1 edges can't connect every vertex, so that is no tree at all.
    const weight = (tree) =>
        tree.length < n - 1 ? Infinity : tree.reduce((sum, edge) => sum + edge[2], 0);

    const base = weight(cheapest(-1, -1));
    const critical = [], pseudo = [];
    for (let i = 0; i < edges.length; i++) {
        const without = cheapest(i, -1);
        const weightWithout = weight(without);
        if (weightWithout > base) {
            critical.push(i);
            continue;
        }
        const forced = cheapest(-1, i);
        const weightForced = weight(forced);
        if (weightForced === base) pseudo.push(i);
    }
    return [critical, pseudo];
}
