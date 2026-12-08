class Solution {
    public TreeNode bstFromPreorder(int[] preorder) {
        return build(preorder, new int[1], Long.MIN_VALUE, Long.MAX_VALUE);
    }

    public TreeNode build(int[] preorder, int[] pos, long low, long high) {
        if (pos[0] == preorder.length || preorder[pos[0]] <= low || preorder[pos[0]] >= high) {
            return null;
        }
        TreeNode node = new TreeNode(preorder[pos[0]++]);
        node.left = build(preorder, pos, low, node.val);
        node.right = build(preorder, pos, node.val, high);
        return node;
    }
}
