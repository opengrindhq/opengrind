class Solution {
    public TreeNode constructFromPrePost(int[] preorder, int[] postorder) {
        if (preorder.length == 0) return null;
        int value = preorder[0];
        if (preorder.length == 1) {
            TreeNode leaf = new TreeNode(value);
            return leaf;
        }
        // The left side starts right after the root in preorder and ends at the left root's place in postorder.
        int leftRoot = preorder[1];
        int leftSize = 1;
        while (postorder[leftSize - 1] != leftRoot) leftSize++;
        int[] leftPre = Arrays.copyOfRange(preorder, 1, 1 + leftSize);
        int[] leftPost = Arrays.copyOfRange(postorder, 0, leftSize);
        int[] rightPre = Arrays.copyOfRange(preorder, 1 + leftSize, preorder.length);
        int[] rightPost = Arrays.copyOfRange(postorder, leftSize, postorder.length - 1);
        TreeNode root = new TreeNode(value);
        root.left = constructFromPrePost(leftPre, leftPost);
        root.right = constructFromPrePost(rightPre, rightPost);
        return root;
    }
}
