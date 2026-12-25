class Solution {
    public boolean canSplitEvenly(TreeNode root) {
        // Gather every node, and the whole tree's sum.
        List<TreeNode> nodes = new ArrayList<>();
        long whole = 0;
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            nodes.add(node);
            whole += node.val;
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        // Cut above each node other than the root: walk the piece below the cut and add it up.
        for (int i = 1; i < nodes.size(); i++) {
            long below = 0;
            stack.push(nodes.get(i));
            while (!stack.isEmpty()) {
                TreeNode current = stack.pop();
                below += current.val;
                if (current.left != null) stack.push(current.left);
                if (current.right != null) stack.push(current.right);
            }
            long rest = whole - below;
            if (below == rest) return true;
        }
        return false;
    }
}
