class Solution {
    public int pathSum(TreeNode root, int targetSum) {
        if (root == null) {
            return 0;
        }
        Map<TreeNode, TreeNode> parent = new HashMap<>();
        parent.put(root, null);
        List<TreeNode> order = new ArrayList<>();
        order.add(root);
        for (int i = 0; i < order.size(); i++) {
            TreeNode node = order.get(i);
            for (TreeNode child : new TreeNode[] {node.left, node.right}) {
                if (child != null) {
                    parent.put(child, node);
                    order.add(child);
                }
            }
        }
        int found = 0;
        for (TreeNode end : order) {
            List<TreeNode> starts = new ArrayList<>(); // every node a path ending here can start at
            List<Long> sums = new ArrayList<>(); // the sum of the path from each of them
            for (TreeNode start = end; start != null; start = parent.get(start)) {
                // Add the values from end up to start again each time, instead of reusing a total.
                long total = end.val;
                for (TreeNode node = end; node != start; ) {
                    node = parent.get(node);
                    total += node.val;
                }
                starts.add(start);
                sums.add(total);
                if (total == targetSum) {
                    found++;
                }
            }
        }
        return found;
    }
}
