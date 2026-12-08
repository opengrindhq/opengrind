function maxSubarrayQueries(arr, queries) {
    const n = arr.length;
    const tree = new Array(4 * n);
    function combine(a, b) {
        if (a === null) return b;
        if (b === null) return a;
        return {
            total: a.total + b.total,
            prefix: Math.max(a.prefix, a.total + b.prefix),
            suffix: Math.max(b.suffix, b.total + a.suffix),
            best: Math.max(a.best, b.best, a.suffix + b.prefix)
        };
    }
    function build(node, lo, hi) {
        if (lo === hi) {
            tree[node] = { total: arr[lo], prefix: arr[lo], suffix: arr[lo], best: arr[lo] };
            return;
        }
        const mid = Math.floor((lo + hi) / 2);
        build(2 * node, lo, mid);
        build(2 * node + 1, mid + 1, hi);
        tree[node] = combine(tree[2 * node], tree[2 * node + 1]);
    }
    function query(node, lo, hi, l, r) {
        if (r < lo || hi < l) return null;
        if (l <= lo && hi <= r) return tree[node];
        const mid = Math.floor((lo + hi) / 2);
        return combine(query(2 * node, lo, mid, l, r), query(2 * node + 1, mid + 1, hi, l, r));
    }
    build(1, 0, n - 1);
    return queries.map((q) => query(1, 0, n - 1, q[0], q[1]).best);
}
