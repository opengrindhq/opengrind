class Solution {
    public boolean isSymmetric(TreeNode root) {
        return mirrors(root.left, root.right);
    }

    private boolean mirrors(TreeNode a, TreeNode b) {
        // a and b land on each other when the tree is folded.
        // Two empty places match; a node against an empty place does not.
        if (a == null || b == null) return a == b;
        return a.val == b.val && mirrors(a.left, b.right) && mirrors(a.right, b.left);
    }
}
