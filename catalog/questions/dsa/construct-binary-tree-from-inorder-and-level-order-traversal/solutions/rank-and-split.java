class Solution {
    public TreeNode constructTree(int[] inorder, int[] levelOrder) {
        Map<Integer, Integer> rank = new HashMap<>();
        for (int i = 0; i < levelOrder.length; i++) rank.put(levelOrder[i], i);
        return build(inorder, rank, 0, inorder.length);
    }

    private TreeNode build(int[] inorder, Map<Integer, Integer> rank, int lo, int hi) {
        if (lo >= hi) return null;
        int top = lo;
        for (int i = lo + 1; i < hi; i++) {
            if (rank.get(inorder[i]) < rank.get(inorder[top])) top = i;
        }
        TreeNode root = new TreeNode(inorder[top]);
        root.left = build(inorder, rank, lo, top);
        root.right = build(inorder, rank, top + 1, hi);
        return root;
    }
}
