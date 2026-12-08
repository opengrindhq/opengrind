/**
 * @param {number} n
 * @param {number} threshold
 * @param {number[][]} queries
 * @return {boolean[]}
 */
function areConnected(n, threshold, queries) {
    const parent = Array.from({ length: n + 1 }, (_, i) => i);
    const root = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    for (let z = threshold + 1; z <= n; z++) {
        for (let m = 2 * z; m <= n; m += z) {
            parent[root(m)] = root(z);
        }
    }
    return queries.map(([a, b]) => root(a) === root(b));
}
