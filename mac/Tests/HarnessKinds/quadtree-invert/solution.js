function invert(root) {
    if (root === null) return null;
    if (root.isLeaf) {
        root.val = !root.val;
    } else {
        for (const c of [root.topLeft, root.topRight, root.bottomLeft, root.bottomRight]) invert(c);
    }
    return root;
}
