function lca(root, p, q) {
    if (root === null || root === p || root === q) return root;
    const left = lca(root.left, p, q);
    const right = lca(root.right, p, q);
    return left && right ? root : left || right;
}
