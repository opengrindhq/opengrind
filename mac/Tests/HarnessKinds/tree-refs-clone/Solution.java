class Solution {
    public TreeNode copyOf(TreeNode original, TreeNode cloned, TreeNode target) {
        if (original == null) return null;
        if (original == target) return cloned;
        TreeNode left = copyOf(original.left, cloned.left, target);
        return left != null ? left : copyOf(original.right, cloned.right, target);
    }
}
