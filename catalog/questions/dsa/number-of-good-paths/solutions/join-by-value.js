/**
 * @param {number[]} vals
 * @param {number[][]} edges
 * @return {number}
 */
function numberOfGoodPaths(vals, edges) {
    const n = vals.length;
    const parent = Array.from({ length: n }, (_, i) => i);
    // For each group, how many of its nodes hold each value.
    let counts = vals.map((v) => new Map([[v, 1]]));

    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };

    // Join edges in order of the larger value at their ends, so each join is made at the value that limits it.
    const order = [...edges].sort(
        (x, y) => Math.max(vals[x[0]], vals[x[1]]) - Math.max(vals[y[0]], vals[y[1]])
    );
    let answer = n;
    for (const [a, b] of order) {
        const w = Math.max(vals[a], vals[b]);
        let ra = find(a), rb = find(b);
        answer += (counts[ra].get(w) || 0) * (counts[rb].get(w) || 0);
        if (counts[ra].size < counts[rb].size) [ra, rb] = [rb, ra];
        parent[rb] = ra;
        for (const [v, c] of counts[rb]) {
            counts[ra].set(v, (counts[ra].get(v) || 0) + c);
        }
        counts[rb] = new Map();
    }
    return answer;
}
