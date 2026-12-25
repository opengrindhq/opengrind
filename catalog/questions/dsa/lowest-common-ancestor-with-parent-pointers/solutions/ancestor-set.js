function lowestCommonAncestor(parent, p, q) {
    const seen = new Set();
    while (p !== -1) {
        seen.add(p);
        p = parent[p];
    }
    while (!seen.has(q)) {
        q = parent[q];
    }
    return q;
}
