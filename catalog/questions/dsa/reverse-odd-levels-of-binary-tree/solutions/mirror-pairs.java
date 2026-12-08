class Solution {
    public TreeNode reverseOddLevels(TreeNode root) {
        if (root != null && root.left != null) swapMirrored(root.left, root.right, 1);
        return root;
    }

    private void swapMirrored(TreeNode left, TreeNode right, int level) {
        if (left == null) return;
        if (level % 2 == 1) {
            int temp = left.val;
            left.val = right.val;
            right.val = temp;
        }
        swapMirrored(left.left, right.right, level + 1);
        swapMirrored(left.right, right.left, level + 1);
    }
}
