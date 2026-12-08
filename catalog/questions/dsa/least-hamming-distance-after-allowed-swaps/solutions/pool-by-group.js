/**
 * @param {number[]} source
 * @param {number[]} target
 * @param {number[][]} allowedSwaps
 * @return {number}
 */
function leastHammingDistance(source, target, allowedSwaps) {
    const n = source.length;
    const parent = Array.from({ length: n }, (_, i) => i);
    const root = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    for (const [a, b] of allowedSwaps) {
        parent[root(a)] = root(b);
    }

    const keyOf = (i, value) => root(i) * 200001 + value;
    const available = new Map();
    for (let i = 0; i < n; i++) {
        const key = keyOf(i, source[i]);
        available.set(key, (available.get(key) || 0) + 1);
    }
    let matched = 0;
    for (let i = 0; i < n; i++) {
        const key = keyOf(i, target[i]);
        const count = available.get(key) || 0;
        if (count > 0) {
            available.set(key, count - 1);
            matched++;
        }
    }
    return n - matched;
}
