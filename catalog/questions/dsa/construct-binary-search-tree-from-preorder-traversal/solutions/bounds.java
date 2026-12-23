class Solution {
    private int pos;

    public TreeNode bstFromPreorder(int[] preorder) {
        pos = 0;
        return build(preorder, Long.MIN_VALUE, Long.MAX_VALUE);
    }

    public TreeNode build(int[] preorder, long low, long high) {
        // The next value joins this subtree only if it lies strictly between the limits.
        if (pos == preorder.length || preorder[pos] <= low || preorder[pos] >= high) {
            return null;
        }
        int value = preorder[pos];
        pos++;
        TreeNode node = new TreeNode(value);
        node.left = build(preorder, low, value);
        node.right = build(preorder, value, high);
        return node;
    }
}
