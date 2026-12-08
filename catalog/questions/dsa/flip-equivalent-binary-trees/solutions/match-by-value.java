class Solution {
    public boolean flipEquiv(TreeNode root1, TreeNode root2) {
        if (root1 == null || root2 == null) return root1 == root2;
        if (root1.val != root2.val) return false;
        // Values are unique, so a child is matched to the child with the same value. -1 stands for no child.
        if (valOf(root1.left) == valOf(root2.left) && valOf(root1.right) == valOf(root2.right)) {
            return flipEquiv(root1.left, root2.left) && flipEquiv(root1.right, root2.right);
        }
        if (valOf(root1.left) == valOf(root2.right) && valOf(root1.right) == valOf(root2.left)) {
            return flipEquiv(root1.left, root2.right) && flipEquiv(root1.right, root2.left);
        }
        return false;
    }

    private int valOf(TreeNode node) {
        return node == null ? -1 : node.val;
    }
}
