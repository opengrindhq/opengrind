class Solution {
    public List<TreeNode> allPossibleFBT(int n) {
        return build(n, new HashMap<>());
    }

    private List<TreeNode> build(int m, Map<Integer, List<TreeNode>> memo) {
        if (m % 2 == 0) return new ArrayList<>();
        if (m == 1) {
            List<TreeNode> leaf = new ArrayList<>();
            leaf.add(new TreeNode(0, null, null));
            return leaf;
        }
        if (memo.containsKey(m)) return memo.get(m);
        List<TreeNode> trees = new ArrayList<>();
        for (int left = 1; left <= m - 2; left += 2) {
            int right = m - 1 - left;
            List<TreeNode> leftTrees = build(left, memo);
            List<TreeNode> rightTrees = build(right, memo);
            for (TreeNode leftTree : leftTrees) {
                for (TreeNode rightTree : rightTrees) {
                    TreeNode tree = new TreeNode(0, leftTree, rightTree);
                    trees.add(tree);
                }
            }
        }
        memo.put(m, trees);
        return trees;
    }
}
