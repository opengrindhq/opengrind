function closestNodes(root, queries) {
    // Read the tree smallest value first: left side, node, right side.
    const values = [];
    const stack = [];
    let node = root;
    while (node || stack.length > 0) {
        while (node) {
            stack.push(node);
            node = node.left;
        }
        const current = stack.pop();
        values.push(current.val);
        node = current.right;
    }

    // How many values are at most q.
    const countAtMost = (q) => {
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            const value = values[mid];
            if (value <= q) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };

    // Position of the first value that is at least q.
    const firstAtLeast = (q) => {
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            const value = values[mid];
            if (value < q) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };

    const answer = [];
    for (const q of queries) {
        const count = countAtMost(q);
        const lower = count > 0 ? values[count - 1] : -1;
        const first = firstAtLeast(q);
        const upper = first < values.length ? values[first] : -1;
        answer.push([lower, upper]);
    }
    return answer;
}
