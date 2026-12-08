class Solution {
    public TreeNode buildTree(int[] pre, boolean[] leaf) {
        int[] pos = {0};
        return build(pre, leaf, pos);
    }

    private TreeNode build(int[] pre, boolean[] leaf, int[] pos) {
        int i = pos[0]++;
        if (leaf[i]) return new TreeNode(pre[i], null, null);
        TreeNode left = build(pre, leaf, pos);
        TreeNode right = build(pre, leaf, pos);
        return new TreeNode(pre[i], left, right);
    }
}
