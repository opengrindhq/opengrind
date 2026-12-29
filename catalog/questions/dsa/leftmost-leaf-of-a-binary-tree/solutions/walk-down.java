class Solution {
    public int leftmostLeaf(TreeNode root) {
        TreeNode node = root;
        while (true) {
            if (node.left != null) node = node.left;
            else if (node.right != null) node = node.right;
            else return node.val;
        }
    }
}
