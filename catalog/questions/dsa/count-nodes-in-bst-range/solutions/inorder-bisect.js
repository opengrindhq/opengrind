function countInRange(root, lows, highs) {
    const values = [];
    const stack = [];
    let node = root;
    while (node != null || stack.length > 0) {
        while (node != null) {
            stack.push(node);
            node = node.left;
        }
        node = stack.pop();
        values.push(node.val);
        node = node.right;
    }
    function countBelow(x) {
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] < x) lo = mid + 1; else hi = mid;
        }
        return lo;
    }
    function countAtMost(x) {
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] <= x) lo = mid + 1; else hi = mid;
        }
        return lo;
    }
    return lows.map((lo, i) => countAtMost(highs[i]) - countBelow(lo));
}
