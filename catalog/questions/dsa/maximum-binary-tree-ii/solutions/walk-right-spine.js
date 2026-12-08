function insertIntoMaxTree(root, val) {
    if (root === null) return new TreeNode(val, null, null);
    if (val > root.val) return new TreeNode(val, root, null);
    root.right = insertIntoMaxTree(root.right, val);
    return root;
}
