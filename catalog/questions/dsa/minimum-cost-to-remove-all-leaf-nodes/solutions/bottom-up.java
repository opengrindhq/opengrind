class Solution {
    public int minLeafCut(TreeNode root) {
        if (root == null) return 0;
        List<TreeNode> order = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            order.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        Map<TreeNode, Integer> cost = new IdentityHashMap<>();
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            int total = 0;
            for (TreeNode child : new TreeNode[]{node.left, node.right}) {
                if (child == null) continue;
                if (child.left == null && child.right == null) total += child.val;
                else total += Math.min(child.val, cost.get(child));
            }
            cost.put(node, total);
        }
        return cost.get(root);
    }
}
