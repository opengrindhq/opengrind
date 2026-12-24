class Solution {
    public boolean flipEquiv(TreeNode root1, TreeNode root2) {
        if (root1 == null || root2 == null) return root1 == root2;
        if (root1.val != root2.val) return false;
        // Values are unique, so a child is matched to the child with the same value. -1 stands for no child.
        int left1 = val(root1.left), right1 = val(root1.right);
        int left2 = val(root2.left), right2 = val(root2.right);
        boolean straight = left1 == left2 && right1 == right2;
        boolean swapped = left1 == right2 && right1 == left2;
        if (straight) return flipEquiv(root1.left, root2.left) && flipEquiv(root1.right, root2.right);
        if (swapped) return flipEquiv(root1.left, root2.right) && flipEquiv(root1.right, root2.left);
        return false;
    }

    private int val(TreeNode node) {
        return node == null ? -1 : node.val;
    }
}
