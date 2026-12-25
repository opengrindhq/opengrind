function lowestCommonAncestor(parent, p, q) {
    let a = p;
    while (a !== -1) {
        let b = q;
        while (b !== -1) {
            if (b === a) {
                return a;
            }
            b = parent[b];
        }
        a = parent[a];
    }
    return -1;
}
