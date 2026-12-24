class Solution {
    public boolean hasPathSum(TreeNode root, int targetSum) {
        if (root == null) {
            return false;
        }
        // One walk notes each node's parent and collects the leaves.
        Map<TreeNode, TreeNode> parent = new IdentityHashMap<>();
        parent.put(root, null);
        List<TreeNode> leaves = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (node.left == null && node.right == null) {
                leaves.add(node);
            }
            for (TreeNode child : new TreeNode[] {node.left, node.right}) {
                if (child != null) {
                    parent.put(child, node);
                    stack.push(child);
                }
            }
        }
        for (TreeNode leaf : leaves) {
            int total = 0;
            TreeNode current = leaf;
            while (current != null) {
                int value = current.val;
                total += value;
                current = parent.get(current);
            }
            if (total == targetSum) {
                return true;
            }
        }
        return false;
    }
}
