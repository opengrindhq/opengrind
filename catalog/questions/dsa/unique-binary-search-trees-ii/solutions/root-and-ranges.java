class Solution {
    public TreeNode[] generateTrees(int n) {
        return build(1, n).toArray(new TreeNode[0]);
    }

    private List<TreeNode> build(int low, int high) {
        List<TreeNode> trees = new ArrayList<>();
        if (low > high) {
            trees.add(null);
            return trees;
        }
        for (int root = low; root <= high; root++) {
            for (TreeNode left : build(low, root - 1)) {
                for (TreeNode right : build(root + 1, high)) {
                    trees.add(new TreeNode(root, left, right));
                }
            }
        }
        return trees;
    }
}
