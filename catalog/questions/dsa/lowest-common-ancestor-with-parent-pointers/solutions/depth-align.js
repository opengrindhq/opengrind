function lowestCommonAncestor(parent, p, q) {
    function depth(v) {
        let d = 0;
        while (parent[v] !== -1) {
            v = parent[v];
            d++;
        }
        return d;
    }

    let dp = depth(p), dq = depth(q);
    while (dp > dq) {
        p = parent[p];
        dp--;
    }
    while (dq > dp) {
        q = parent[q];
        dq--;
    }
    while (p !== q) {
        p = parent[p];
        q = parent[q];
    }
    return p;
}
