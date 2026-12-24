class Solution {
    public TreeNode[] generateTrees(int n) {
        List<TreeNode> trees = build(1, n);
        return trees.toArray(new TreeNode[0]);
    }

    private List<TreeNode> build(int low, int high) {
        List<TreeNode> trees = new ArrayList<>();
        // An empty range gives one empty tree, so a missing child is allowed.
        if (low > high) {
            trees.add(null);
            return trees;
        }
        for (int root = low; root <= high; root++) {
            List<TreeNode> lefts = build(low, root - 1);
            List<TreeNode> rights = build(root + 1, high);
            for (TreeNode left : lefts) {
                for (TreeNode right : rights) {
                    TreeNode tree = new TreeNode(root, left, right);
                    trees.add(tree);
                }
            }
        }
        return trees;
    }
}
