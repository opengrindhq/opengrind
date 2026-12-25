class Solution {
    public long kthLargestLevelSum(TreeNode root, int k) {
        List<Long> totals = new ArrayList<>();
        List<TreeNode> level = new ArrayList<>();
        level.add(root);
        while (!level.isEmpty()) {
            long total = 0;
            List<TreeNode> next = new ArrayList<>();
            for (TreeNode node : level) {
                total += node.val;
                if (node.left != null) next.add(node.left);
                if (node.right != null) next.add(node.right);
            }
            totals.add(total);
            level = next;
        }
        if (totals.size() < k) return -1;
        totals.sort(Collections.reverseOrder()); // largest first
        return totals.get(k - 1);
    }
}
