class Solution {
    public TreeNode constructFromPrePost(int[] preorder, int[] postorder) {
        Map<Integer, Integer> position = new HashMap<>();
        for (int i = 0; i < postorder.length; i++) position.put(postorder[i], i);
        return build(preorder, position, 0, 0, preorder.length);
    }

    private TreeNode build(int[] preorder, Map<Integer, Integer> position, int preStart, int postStart, int size) {
        if (size == 0) return null;
        TreeNode root = new TreeNode(preorder[preStart]);
        if (size == 1) return root;
        int leftSize = position.get(preorder[preStart + 1]) - postStart + 1;
        root.left = build(preorder, position, preStart + 1, postStart, leftSize);
        root.right = build(preorder, position, preStart + 1 + leftSize, postStart + leftSize, size - 1 - leftSize);
        return root;
    }
}
