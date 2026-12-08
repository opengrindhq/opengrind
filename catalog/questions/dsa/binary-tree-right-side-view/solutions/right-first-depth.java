class Solution {
    public List<Integer> rightSideView(TreeNode root) {
        List<Integer> result = new ArrayList<>();
        collect(root, 0, result);
        return result;
    }

    private void collect(TreeNode node, int depth, List<Integer> result) {
        if (node == null) return;
        if (depth == result.size()) result.add(node.val);
        collect(node.right, depth + 1, result);
        collect(node.left, depth + 1, result);
    }
}
