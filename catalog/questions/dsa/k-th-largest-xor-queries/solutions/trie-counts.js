function kthLargestXorQueries(kinds, xs, ks) {
    // Each value is a path of its 30 bits from node 1, highest first.
    // counts[node] is how many stored values pass through it.
    const counts = new Map();
    const bump = (node) => counts.set(node, (counts.get(node) || 0) + 1);
    const add = (value) => {
        let node = 1;
        bump(node);
        for (let bit = 29; bit >= 0; bit--) {
            node = node * 2 + ((value >> bit) & 1);
            bump(node);
        }
    };
    const kth = (k) => {
        let node = 1, value = 0;
        for (let level = 0; level < 30; level++) {
            // The 1 branch: its values are all larger than those in the 0 branch.
            const right = node * 2 + 1;
            const rightCount = counts.get(right) || 0;
            if (rightCount >= k) {
                node = right;
                value = value * 2 + 1;
            } else {
                k -= rightCount;
                node = right - 1;
                value = value * 2;
            }
        }
        return value;
    };
    const outputs = [];
    for (let i = 0; i < kinds.length; i++) {
        if (kinds[i] === 1) {
            add(xs[i]);
        } else {
            const v = kth(ks[i]);
            const result = (xs[i] ^ v) % 1000000007;
            outputs.push(result);
            add(result);
        }
    }
    return outputs;
}
