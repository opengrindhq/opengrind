class Solution {
    public TreeNode[] delNodes(TreeNode root, int[] toDelete) {
        Set<Integer> deleted = new HashSet<>();
        for (int value : toDelete) deleted.add(value);
        // Record each node's parent first, without changing the tree.
        Map<TreeNode, TreeNode> parent = new HashMap<>();
        List<TreeNode> nodes = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        if (root != null) {
            stack.push(root);
            parent.put(root, null);
        }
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
        List<TreeNode> forest = new ArrayList<>();
        for (TreeNode node : nodes) {
            boolean gone = deleted.contains(node.val);
            TreeNode above = parent.get(node);
            // A survivor with no surviving parent is the top of a tree of its own.
            boolean top = !gone && (above == null || deleted.contains(above.val));
            if (top) forest.add(copy(node, deleted));
        }
        return forest.toArray(new TreeNode[0]);
    }

    // A fresh copy of the surviving part under node; a deleted node ends the copy.
    private TreeNode copy(TreeNode node, Set<Integer> deleted) {
        if (node == null || deleted.contains(node.val)) return null;
        TreeNode fresh = new TreeNode(node.val);
        fresh.left = copy(node.left, deleted);
        fresh.right = copy(node.right, deleted);
        return fresh;
    }
}
