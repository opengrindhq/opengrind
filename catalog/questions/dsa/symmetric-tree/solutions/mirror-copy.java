class Solution {
    public boolean isSymmetric(TreeNode root) {
        return same(root, mirror(root));
    }

    private TreeNode mirror(TreeNode node) {
        // The copy's left side is the mirrored right side, and its right side the mirrored left side.
        if (node == null) return null;
        return new TreeNode(node.val, mirror(node.right), mirror(node.left));
    }

    private boolean same(TreeNode a, TreeNode b) {
        // a is a place in the tree, b the same place in the copy. Two empty places agree.
        if (a == null || b == null) return a == b;
        return a.val == b.val && same(a.left, b.left) && same(a.right, b.right);
    }
}
