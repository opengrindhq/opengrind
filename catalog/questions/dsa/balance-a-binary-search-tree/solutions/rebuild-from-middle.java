class Solution {
    public TreeNode balanceBst(TreeNode root) {
        List<Integer> values = new ArrayList<>();
        Deque<TreeNode> pending = new ArrayDeque<>();
        TreeNode node = root;
        while (!pending.isEmpty() || node != null) {
            while (node != null) {
                pending.push(node);
                node = node.left;
            }
            node = pending.pop();
            values.add(node.val);
            node = node.right;
        }
        return buildRange(values, 0, values.size());
    }

    private TreeNode buildRange(List<Integer> values, int lo, int hi) {
        if (lo >= hi) return null;
        int mid = (lo + hi) / 2;
        return new TreeNode(values.get(mid), buildRange(values, lo, mid), buildRange(values, mid + 1, hi));
    }
}
