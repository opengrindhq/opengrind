class Solution {
    public int goodNodes(TreeNode root) {
        if (root == null) {
            return 0;
        }
        // Record each node's parent by walking the tree once.
        Map<TreeNode, TreeNode> parent = new IdentityHashMap<>();
        List<TreeNode> nodes = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            nodes.add(node);
            for (TreeNode child : new TreeNode[] {node.left, node.right}) {
                if (child != null) {
                    parent.put(child, node);
                    stack.push(child);
                }
            }
        }
        int count = 0;
        for (TreeNode node : nodes) {
            boolean good = true;
            TreeNode current = node;
            while (current != null) {
                int value = current.val;
                if (value > node.val) {
                    good = false;
                    break;
                }
                current = parent.get(current);
            }
            if (good) {
                count++;
            }
        }
        return count;
    }
}
