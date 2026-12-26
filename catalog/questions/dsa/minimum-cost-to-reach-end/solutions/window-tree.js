function minCost(arr, k) {
    const n = arr.length;
    const order = Array.from({ length: n }, (_, i) => i).sort((x, y) => arr[x] - arr[y]);
    const values = order.map(i => arr[i]);
    const pos = new Array(n);
    order.forEach((i, p) => { pos[i] = p; });
    let size = 1;
    while (size < n) size *= 2;
    const INF = 1e15;
    const below = new Array(2 * size).fill(INF);
    const above = new Array(2 * size).fill(INF);
    const update = (tree, p, v) => {
        p += size;
        tree[p] = v;
        for (p >>= 1; p >= 1; p >>= 1) tree[p] = Math.min(tree[2 * p], tree[2 * p + 1]);
    };
    const query = (tree, l, r) => {
        let res = INF;
        l += size;
        r += size;
        while (l < r) {
            if (l & 1) res = Math.min(res, tree[l++]);
            if (r & 1) res = Math.min(res, tree[--r]);
            l >>= 1;
            r >>= 1;
        }
        return res;
    };
    // Counts the values below x (inclusive = false) or at most x (inclusive = true).
    const bound = (x, inclusive) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const m = (lo + hi) >> 1;
            if (inclusive ? values[m] <= x : values[m] < x) lo = m + 1; else hi = m;
        }
        return lo;
    };
    const dp = new Array(n).fill(0);
    for (let j = 1; j < n; j++) {
        const i = j - 1;
        const height = arr[i];
        update(below, pos[i], dp[i] - height);
        update(above, pos[i], dp[i] + height);
        if (j - 1 - k >= 0) {
            const old = j - 1 - k;
            update(below, pos[old], INF);
            update(above, pos[old], INF);
        }
        const hi = bound(arr[j], true);
        const lo = bound(arr[j], false);
        const under = query(below, 0, hi);
        const over = query(above, lo, n);
        const up = under + arr[j];
        const down = over - arr[j];
        dp[j] = Math.min(up, down);
    }
    return dp[n - 1];
}
