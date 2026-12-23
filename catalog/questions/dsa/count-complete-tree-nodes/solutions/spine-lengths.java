class Solution {
    public int countNodes(TreeNode root) {
        if (root == null) return 0;
        int leftLen = 0, rightLen = 0;
        for (TreeNode node = root; node != null; node = node.left) leftLen++;
        for (TreeNode node = root; node != null; node = node.right) rightLen++;
        // What the tree holds if all of its leftLen levels are full.
        int ifFull = (1 << leftLen) - 1;
        boolean full = leftLen == rightLen;
        if (full) return ifFull;
        // At least one child's subtree is full and returns at once.
        int leftCount = countNodes(root.left);
        int rightCount = countNodes(root.right);
        int total = 1 + leftCount + rightCount;
        return total;
    }
}
