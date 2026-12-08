function closestNodes(root, queries) {
    const values = [];
    const stack = [];
    let node = root;
    while (node || stack.length > 0) {
        while (node) {
            stack.push(node);
            node = node.left;
        }
        node = stack.pop();
        values.push(node.val);
        node = node.right;
    }
    // How many values are at most q.
    const countAtMost = (q) => {
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] <= q) lo = mid + 1; else hi = mid;
        }
        return lo;
    };
    // Index of the first value that is at least q.
    const firstAtLeast = (q) => {
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] < q) lo = mid + 1; else hi = mid;
        }
        return lo;
    };
    return queries.map((q) => {
        const above = countAtMost(q);
        const atLeast = firstAtLeast(q);
        const lower = above === 0 ? -1 : values[above - 1];
        const upper = atLeast === values.length ? -1 : values[atLeast];
        return [lower, upper];
    });
}
