class Solution {
    public List<Integer> leftSideView(TreeNode root) {
        List<Integer> result = new ArrayList<>();
        record(root, 0, result);
        return result;
    }

    private void record(TreeNode node, int depth, List<Integer> result) {
        if (node == null) return;
        if (depth == result.size()) result.add(node.val);
        record(node.left, depth + 1, result);
        record(node.right, depth + 1, result);
    }
}
