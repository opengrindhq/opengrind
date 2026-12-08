class Solution {
    public int countNodes(TreeNode root) {
        if (root == null) return 0;
        int leftLen = 0, rightLen = 0;
        for (TreeNode node = root; node != null; node = node.left) leftLen++;
        for (TreeNode node = root; node != null; node = node.right) rightLen++;
        // Every level is full, so the count is 2^height - 1.
        if (leftLen == rightLen) return (1 << leftLen) - 1;
        return 1 + countNodes(root.left) + countNodes(root.right);
    }
}
