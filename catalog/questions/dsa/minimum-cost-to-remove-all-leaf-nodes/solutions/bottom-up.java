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
            TreeNode parent = order.get(i);
            cost.put(parent, 0);
            for (TreeNode child : new TreeNode[]{parent.left, parent.right}) {
                if (child == null) continue;
                int soFar = cost.get(parent);
                boolean leaf = child.left == null && child.right == null;
                int below = leaf ? Integer.MAX_VALUE : cost.get(child);
                int price = Math.min(child.val, below);
                int total = soFar + price;
                cost.put(parent, total);
            }
        }
        return cost.get(root);
    }
}
