/**
 * @param {number} n
 * @param {number} k
 * @param {number} m
 * @return {number}
 */
function countEdgeDeletions(n, k, m) {
    const edges = [];
    for (let a = 1; a <= n; a++) {
        for (let b = a + 1; b <= n; b++) {
            edges.push([a, b]);
        }
    }
    const sets = 1n << BigInt(edges.length);
    let count = 0;
    // Each mask is one set of deleted edges: bit i says whether edge i goes.
    for (let mask = 0n; mask < sets; mask++) {
        const kept = edges.filter((edge, i) => (mask >> BigInt(i) & 1n) === 0n);
        const deleted = edges.length - kept.length;
        let label = Array.from({length: n + 1}, (_, v) => v);
        let pieces = n;
        for (const [a, b] of kept) {
            if (label[a] !== label[b]) {
                const old = label[b];
                const fresh = label[a];
                label = label.map((x) => (x === old ? fresh : x));
                pieces--;
            }
        }
        if (pieces === k && deleted > 0) {
            count++;
        }
    }
    return count % m;
}
