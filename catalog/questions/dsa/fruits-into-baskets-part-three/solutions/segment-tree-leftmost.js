function numOfUnplacedFruits(fruits, baskets) {
    const n = baskets.length;
    let size = 1;
    while (size < n) {
        size *= 2;
    }
    // tree[node] holds the largest free capacity under node. Leaves hold the baskets, and 0 once taken.
    const tree = new Array(2 * size).fill(0);
    for (let i = 0; i < n; i++) {
        tree[size + i] = baskets[i];
    }
    for (let node = size - 1; node >= 1; node--) {
        tree[node] = Math.max(tree[2 * node], tree[2 * node + 1]);
    }
    let unplaced = 0;
    for (const fruit of fruits) {
        if (tree[1] < fruit) {
            unplaced++;
            continue;
        }
        // Walk down to the leftmost basket that can hold this fruit type.
        let node = 1;
        while (node < size) {
            node = tree[2 * node] >= fruit ? 2 * node : 2 * node + 1;
        }
        tree[node] = 0;
        for (node >>= 1; node >= 1; node >>= 1) {
            tree[node] = Math.max(tree[2 * node], tree[2 * node + 1]);
        }
    }
    return unplaced;
}
