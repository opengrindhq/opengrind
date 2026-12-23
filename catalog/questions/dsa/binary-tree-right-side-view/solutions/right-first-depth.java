class Solution {
    public List<Integer> rightSideView(TreeNode root) {
        List<Integer> result = new ArrayList<>();
        visit(root, 0, result);
        return result;
    }

    private void visit(TreeNode node, int depth, List<Integer> result) {
        if (node == null) return;
        // result holds one value for each depth met so far, so the two are equal only at a new depth.
        if (depth == result.size()) result.add(node.val);
        int below = depth + 1;
        visit(node.right, below, result);
        visit(node.left, below, result);
    }
}
