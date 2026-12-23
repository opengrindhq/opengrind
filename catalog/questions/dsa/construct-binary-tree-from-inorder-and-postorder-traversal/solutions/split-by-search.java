class Solution {
    public TreeNode buildTree(int[] inorder, int[] postorder) {
        return build(inorder, postorder, 0, inorder.length, 0, postorder.length);
    }

    // Positions inLo to inHi - 1 of inorder and postLo to postHi - 1 of postorder describe the same subtree.
    private TreeNode build(int[] inorder, int[] postorder, int inLo, int inHi, int postLo, int postHi) {
        if (inLo >= inHi) return null;
        int rootAt = postHi - 1;
        int rootValue = postorder[rootAt];
        int mid = inLo;
        while (inorder[mid] != rootValue) {
            mid++;
        }
        int leftSize = mid - inLo;
        int postMid = postLo + leftSize;
        TreeNode node = new TreeNode(rootValue);
        node.left = build(inorder, postorder, inLo, mid, postLo, postMid);
        node.right = build(inorder, postorder, mid + 1, inHi, postMid, rootAt);
        return node;
    }
}
