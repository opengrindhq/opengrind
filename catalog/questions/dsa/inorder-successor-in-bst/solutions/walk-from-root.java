class Solution {
    public TreeNode inorderSuccessor(TreeNode root, TreeNode p) {
        TreeNode candidate = null;
        TreeNode node = root;
        while (node != null) {
            if (node.val > p.val) {
                candidate = node;
                node = node.left;
            } else {
                node = node.right;
            }
        }
        return candidate;
    }
}
