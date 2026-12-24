class Solution {
    private int count = 0;

    public int countUnivalueSubtrees(TreeNode root) {
        count = 0;
        isUnivalue(root);
        return count;
    }

    // True when the subtree under node holds one value; counts each such subtree.
    private boolean isUnivalue(TreeNode node) {
        if (node == null) return true;
        // Ask both sides before deciding, so every subtree below gets counted.
        boolean leftOk = isUnivalue(node.left);
        boolean rightOk = isUnivalue(node.right);
        boolean leftSame = node.left == null || node.left.val == node.val;
        boolean rightSame = node.right == null || node.right.val == node.val;
        boolean univalue = leftOk && rightOk && leftSame && rightSame;
        if (univalue) count++;
        return univalue;
    }
}
