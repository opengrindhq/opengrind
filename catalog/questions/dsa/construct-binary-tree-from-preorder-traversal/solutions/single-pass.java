class Solution {
    // A field, so every call moves the same position.
    private int pos;

    public TreeNode buildTree(int[] pre, boolean[] leaf) {
        pos = 0;
        return build(pre, leaf);
    }

    private TreeNode build(int[] pre, boolean[] leaf) {
        int i = pos;
        // Move on before building the children: they read from here.
        pos++;
        int value = pre[i];
        if (leaf[i]) return new TreeNode(value, null, null);
        TreeNode left = build(pre, leaf);
        // The left subtree is complete, so pos is now at the first value of the right one.
        TreeNode right = build(pre, leaf);
        return new TreeNode(value, left, right);
    }
}
