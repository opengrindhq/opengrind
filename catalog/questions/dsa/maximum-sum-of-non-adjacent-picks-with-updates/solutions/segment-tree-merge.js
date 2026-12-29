function bestPicksSumAfterUpdates(nums, queries) {
    const NEG = -Infinity;  // stands in for "no such choice"
    const MOD = 1000000007;
    const n = nums.length;
    let size = 1;
    while (size < n) size *= 2;

    // The best sums for each node's stretch, by which of its two ends are picked.
    // The children of a node are at 2 * node and 2 * node + 1; the leaves start at size.
    const none = new Array(2 * size).fill(0);
    const last = new Array(2 * size).fill(NEG);
    const first = new Array(2 * size).fill(NEG);
    const both = new Array(2 * size).fill(0);

    const setLeaf = (node, value) => {
        none[node] = 0;
        last[node] = NEG;
        first[node] = NEG;
        both[node] = value;
    };

    // At the cut, left's last and right's first may not both be picked.
    const merge = (node) => {
        const left = 2 * node, right = 2 * node + 1;
        none[node] = Math.max(none[left] + none[right], none[left] + first[right], last[left] + none[right]);
        last[node] = Math.max(none[left] + last[right], none[left] + both[right], last[left] + last[right]);
        first[node] = Math.max(first[left] + none[right], first[left] + first[right], both[left] + none[right]);
        both[node] = Math.max(first[left] + last[right], first[left] + both[right], both[left] + last[right]);
    };

    // Padding leaves hold 0, which never changes the best sum.
    for (let i = 0; i < size; i++) setLeaf(size + i, i < n ? nums[i] : 0);
    for (let node = size - 1; node >= 1; node--) merge(node);

    let total = 0;
    for (const [pos, value] of queries) {
        let node = size + pos;
        setLeaf(node, value);
        while (node > 1) {
            node >>= 1;
            merge(node);
        }
        const best = Math.max(none[1], last[1], first[1], both[1]);
        total = (total + best) % MOD;
    }
    return total;
}
