class Solution {
    public boolean canSplitEvenly(TreeNode root) {
        // Parents come before their children in this order, so reading it backwards handles children first.
        List<TreeNode> order = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            order.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        Map<TreeNode, Long> totalOf = new HashMap<>();
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            long left = node.left != null ? totalOf.get(node.left) : 0;
            long right = node.right != null ? totalOf.get(node.right) : 0;
            long total = node.val + left + right;
            totalOf.put(node, total);
        }
        long whole = totalOf.get(root);
        // The root comes first in the list. It has no edge above it, so it is skipped.
        for (int i = 1; i < order.size(); i++) {
            TreeNode cut = order.get(i);
            long below = totalOf.get(cut);
            long rest = whole - below;
            if (below == rest) return true;
        }
        return false;
    }
}
