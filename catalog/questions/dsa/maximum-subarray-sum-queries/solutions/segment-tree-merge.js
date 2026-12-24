function maxSubarrayQueries(arr, queries) {
    const n = arr.length;
    // tree[node] sums up one stretch of the list in four numbers.
    // The children of a node are at 2 * node and 2 * node + 1.
    const tree = new Array(4 * n);

    // null is a part with nothing of the range in it.
    function join(a, b) {
        if (a === null) return b;
        if (b === null) return a;
        const crossing = a.suffix + b.prefix;
        return {
            total: a.total + b.total,
            prefix: Math.max(a.prefix, a.total + b.prefix),
            suffix: Math.max(b.suffix, b.total + a.suffix),
            best: Math.max(a.best, b.best, crossing)
        };
    }

    function build(node, lo, hi) {
        if (lo === hi) {
            tree[node] = { total: arr[lo], prefix: arr[lo], suffix: arr[lo], best: arr[lo] };
            return tree[node];
        }
        const mid = Math.floor((lo + hi) / 2);
        const left = build(2 * node, lo, mid);
        const right = build(2 * node + 1, mid + 1, hi);
        const joined = join(left, right);
        tree[node] = joined;
        return joined;
    }

    function query(node, lo, hi, l, r) {
        if (r < lo || hi < l) return null;
        if (l <= lo && hi <= r) return tree[node];
        const mid = Math.floor((lo + hi) / 2);
        const left = query(2 * node, lo, mid, l, r);
        const right = query(2 * node + 1, mid + 1, hi, l, r);
        return join(left, right);
    }

    build(1, 0, n - 1);
    return queries.map((q) => query(1, 0, n - 1, q[0], q[1]).best);
}
