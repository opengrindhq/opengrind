class Solution {
    public TreeNode sufficientSubset(TreeNode root, int limit) {
        if (root == null) return null;
        // Each node with the total of its path from the root. A parent is always listed before its children.
        ArrayList<TreeNode> order = new ArrayList<>();
        ArrayList<Long> totals = new ArrayList<>();
        ArrayList<TreeNode> stackNodes = new ArrayList<>();
        ArrayList<Long> stackTotals = new ArrayList<>();
        stackNodes.add(root);
        stackTotals.add((long) root.val);
        while (!stackNodes.isEmpty()) {
            int last = stackNodes.size() - 1;
            TreeNode node = stackNodes.remove(last);
            long total = stackTotals.remove(last);
            order.add(node);
            totals.add(total);
            if (node.left != null) {
                stackNodes.add(node.left);
                stackTotals.add(total + node.left.val);
            }
            if (node.right != null) {
                stackNodes.add(node.right);
                stackTotals.add(total + node.right.val);
            }
        }
        HashMap<TreeNode, Boolean> alive = new HashMap<>();
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            long total = totals.get(i);
            boolean keep;
            if (node.left == null && node.right == null) {
                keep = total >= limit;
            } else {
                if (node.left != null && !alive.get(node.left)) node.left = null;
                if (node.right != null && !alive.get(node.right)) node.right = null;
                keep = node.left != null || node.right != null;
            }
            alive.put(node, keep);
        }
        return alive.get(root) ? root : null;
    }
}
