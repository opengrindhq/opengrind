/**
 * @param {number[]} source
 * @param {number[]} target
 * @param {number[][]} allowedSwaps
 * @return {number}
 */
function leastHammingDistance(source, target, allowedSwaps) {
    const n = source.length;
    const parent = Array.from({ length: n }, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    for (const [a, b] of allowedSwaps) {
        const ra = find(a), rb = find(b);
        parent[ra] = rb;
    }
    const group = source.map((_, i) => find(i));

    // How many copies of each value the source offers inside each group.
    // One number holds the group and the value: values stay below 200001.
    const available = new Map();
    for (let i = 0; i < n; i++) {
        const key = group[i] * 200001 + source[i];
        available.set(key, (available.get(key) || 0) + 1);
    }

    let matched = 0;
    for (let i = 0; i < n; i++) {
        const key = group[i] * 200001 + target[i];
        const copies = available.get(key) || 0;
        if (copies > 0) {
            available.set(key, copies - 1); // this copy is used up
            matched++;
        }
    }
    return n - matched;
}
