class Solution {
    public TreeNode constructFromPrePost(int[] preorder, int[] postorder) {
        Map<Integer, Integer> position = new HashMap<>();
        for (int i = 0; i < postorder.length; i++) position.put(postorder[i], i);
        return build(preorder, position, 0, 0, preorder.length);
    }

    private TreeNode build(int[] preorder, Map<Integer, Integer> position, int preStart, int postStart, int size) {
        if (size == 0) return null;
        int value = preorder[preStart];
        if (size == 1) {
            TreeNode leaf = new TreeNode(value);
            return leaf;
        }
        int leftRoot = preorder[preStart + 1];
        int leftEnd = position.get(leftRoot);
        int leftSize = leftEnd - postStart + 1;
        int rightSize = size - 1 - leftSize;
        TreeNode root = new TreeNode(value);
        root.left = build(preorder, position, preStart + 1, postStart, leftSize);
        root.right = build(preorder, position, preStart + 1 + leftSize, postStart + leftSize, rightSize);
        return root;
    }
}
