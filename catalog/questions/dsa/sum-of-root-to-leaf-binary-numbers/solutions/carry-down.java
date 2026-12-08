class Solution {
    public int sumRootToLeaf(TreeNode root) {
        return walk(root, 0);
    }

    private int walk(TreeNode node, int soFar) {
        if (node == null) return 0;
        soFar = soFar * 2 + node.val;
        if (node.left == null && node.right == null) return soFar;
        return walk(node.left, soFar) + walk(node.right, soFar);
    }
}
