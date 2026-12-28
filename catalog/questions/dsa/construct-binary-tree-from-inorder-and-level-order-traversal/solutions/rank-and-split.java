class Solution {
    public TreeNode constructTree(int[] inorder, int[] levelOrder) {
        // rank maps each value to its place in the level order: a smaller place is never lower in the tree.
        Map<Integer, Integer> rank = new HashMap<>();
        for (int place = 0; place < levelOrder.length; place++) rank.put(levelOrder[place], place);
        return build(inorder, rank, 0, inorder.length);
    }

    // inorder[lo..hi-1] holds one whole subtree.
    private TreeNode build(int[] inorder, Map<Integer, Integer> rank, int lo, int hi) {
        int size = hi - lo;
        if (size == 0) return null;
        int top = lo;
        int best = rank.get(inorder[lo]);
        for (int i = lo + 1; i < hi; i++) {
            int place = rank.get(inorder[i]);
            if (place < best) {
                top = i;
                best = place;
            }
        }
        int rootValue = inorder[top];
        TreeNode root = new TreeNode(rootValue);
        root.left = build(inorder, rank, lo, top);
        root.right = build(inorder, rank, top + 1, hi);
        return root;
    }
}
