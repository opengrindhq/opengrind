/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function countComponents(n, edges) {
    const label = Array.from({ length: n }, (_, i) => i);
    for (const [a, b] of edges) {
        const old = label[b], keep = label[a];
        if (old !== keep) {
            for (let i = 0; i < n; i++) {
                if (label[i] === old) {
                    label[i] = keep;
                }
            }
        }
    }
    return new Set(label).size;
}
