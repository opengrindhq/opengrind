function lowestCommonAncestor(parent, p, q) {
    let a = p, b = q;
    while (a !== b) {
        // Stepping past the root restarts a pointer at the other node, so both walk depth(p) + depth(q) steps.
        a = a === -1 ? q : parent[a];
        b = b === -1 ? p : parent[b];
    }
    return a;
}
