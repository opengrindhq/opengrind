/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number[][]} query
 * @return {number[]}
 */
function minimumCost(n, edges, query) {
    // Every weight is below 2^17, so all 17 bits set is the identity for AND.
    const allBits = (1 << 17) - 1;
    const parent = Array.from({ length: n }, (_, i) => i);
    // cost[root] is the AND of every link weight inside that root's piece of stations.
    const cost = new Array(n).fill(allBits);
    const root = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    for (const [u, v, w] of edges) {
        const ru = root(u), rv = root(v);
        if (ru !== rv) {
            parent[ru] = rv;
            cost[rv] &= cost[ru] & w;
        } else {
            cost[ru] &= w;
        }
    }
    return query.map(([s, t]) => {
        const rs = root(s), rt = root(t);
        return rs === rt ? cost[rs] : -1;
    });
}
