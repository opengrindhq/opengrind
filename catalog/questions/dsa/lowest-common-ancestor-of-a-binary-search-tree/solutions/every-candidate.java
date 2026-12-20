class Solution {
    private boolean holds(TreeNode top, TreeNode target) {
        Deque<TreeNode> waiting = new ArrayDeque<>();
        waiting.push(top);
        while (!waiting.isEmpty()) {
            TreeNode cur = waiting.pop();
            if (cur == target) return true;
            if (cur.left != null) waiting.push(cur.left);
            if (cur.right != null) waiting.push(cur.right);
        }
        return false;
    }

    public TreeNode lowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q) {
        List<TreeNode> nodes = new ArrayList<>();
        List<Integer> depths = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        Deque<Integer> stackDepths = new ArrayDeque<>();
        stack.push(root);
        stackDepths.push(0);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            int depth = stackDepths.pop();
            nodes.add(node);
            depths.add(depth);
            if (node.left != null) {
                stack.push(node.left);
                stackDepths.push(depth + 1);
            }
            if (node.right != null) {
                stack.push(node.right);
                stackDepths.push(depth + 1);
            }
        }

        TreeNode best = null;
        int deepest = -1;
        for (int i = 0; i < nodes.size(); i++) {
            TreeNode node = nodes.get(i);
            int depth = depths.get(i);
            boolean deeper = depth > deepest;  // only a deeper node can beat the best so far
            boolean found = deeper && holds(node, p);  // p is in this node's subtree
            boolean both = found && holds(node, q);  // and so is q
            if (both) {
                best = node;
                deepest = depth;
            }
        }
        return best;
    }
}
