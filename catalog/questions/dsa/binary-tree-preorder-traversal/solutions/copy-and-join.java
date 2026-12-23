class Solution {
    public int[] preorderTraversal(TreeNode root) {
        if (root == null) return new int[0];
        int[] left = preorderTraversal(root.left);
        int[] right = preorderTraversal(root.right);
        // joined: this node, then its whole left side, then its whole right side.
        int[] joined = new int[1 + left.length + right.length];
        joined[0] = root.val;
        System.arraycopy(left, 0, joined, 1, left.length);
        System.arraycopy(right, 0, joined, 1 + left.length, right.length);
        return joined;
    }
}
