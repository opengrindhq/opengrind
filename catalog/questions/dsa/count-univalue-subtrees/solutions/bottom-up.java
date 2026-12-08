class Solution {
    public int countUnivalueSubtrees(TreeNode root) {
        int[] count = new int[1];
        univalue(root, count);
        return count[0];
    }

    // True when the subtree under node holds one value; counts each such subtree.
    private boolean univalue(TreeNode node, int[] count) {
        if (node == null) return true;
        boolean leftOk = univalue(node.left, count);
        boolean rightOk = univalue(node.right, count);
        if (!leftOk || !rightOk) return false;
        if (node.left != null && node.left.val != node.val) return false;
        if (node.right != null && node.right.val != node.val) return false;
        count[0]++;
        return true;
    }
}
