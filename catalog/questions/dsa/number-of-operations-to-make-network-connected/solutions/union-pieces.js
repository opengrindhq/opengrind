/**
 * @param {number} n
 * @param {number[][]} connections
 * @return {number}
 */
function makeConnected(n, connections) {
    if (connections.length < n - 1) return -1;
    const parent = Array.from({ length: n }, (_, i) => i);
    const root = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    let pieces = n;
    for (const [a, b] of connections) {
        const ra = root(a), rb = root(b);
        if (ra !== rb) {
            // Only a cable that joins two pieces lowers the count; a loop-closing cable is spare.
            parent[ra] = rb;
            pieces--;
        }
    }
    return pieces - 1;
}
