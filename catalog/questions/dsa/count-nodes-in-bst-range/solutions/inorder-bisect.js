function countInRange(root, lows, highs) {
    // Read the tree smallest value first: left side, node, right side.
    const values = [];
    const stack = [];
    let node = root;
    while (node != null || stack.length > 0) {
        while (node != null) {
            stack.push(node);
            node = node.left;
        }
        const current = stack.pop();
        values.push(current.val);
        node = current.right;
    }

    // How many values are below start.
    function countBelow(start) {
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            const value = values[mid];
            if (value < start) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }

    // How many values are at or below end.
    function countAtMost(end) {
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            const value = values[mid];
            if (value <= end) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }

    const out = [];
    for (let i = 0; i < lows.length; i++) {
        const low = lows[i], high = highs[i];
        const below = countBelow(low);
        const upto = countAtMost(high);
        const count = upto - below;
        out.push(count);
    }
    return out;
}
