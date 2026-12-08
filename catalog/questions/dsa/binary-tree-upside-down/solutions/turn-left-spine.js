function upsideDownBinaryTree(root) {
    if (!root || !root.left) return root;
    const newRoot = upsideDownBinaryTree(root.left);
    root.left.left = root.right;
    root.left.right = root;
    root.left = null;
    root.right = null;
    return newRoot;
}
