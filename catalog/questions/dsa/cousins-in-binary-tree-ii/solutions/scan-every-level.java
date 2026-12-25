class Solution {
    private static class Found {
        final TreeNode node;
        final int depth;
        final TreeNode parent;

        Found(TreeNode node, int depth, TreeNode parent) {
            this.node = node;
            this.depth = depth;
            this.parent = parent;
        }
    }

    public TreeNode replaceValueInTree(TreeNode root) {
        // Record every node with its depth and parent.
        List<Found> found = new ArrayList<>();
        Deque<Found> stack = new ArrayDeque<>();
        stack.push(new Found(root, 0, null));
        while (!stack.isEmpty()) {
            Found entry = stack.pop();
            found.add(entry);
            if (entry.node.left != null) {
                stack.push(new Found(entry.node.left, entry.depth + 1, entry.node));
            }
            if (entry.node.right != null) {
                stack.push(new Found(entry.node.right, entry.depth + 1, entry.node));
            }
        }
        // Work out every new value before writing any, so each total reads original values.
        List<Integer> totals = new ArrayList<>();
        for (Found entry : found) {
            List<TreeNode> cousins = new ArrayList<>();
            for (Found other : found) {
                if (other.depth == entry.depth && other.parent != entry.parent) {
                    cousins.add(other.node);
                }
            }
            int total = 0;
            for (TreeNode cousin : cousins) {
                total += cousin.val;
            }
            totals.add(total);
        }
        for (int i = 0; i < found.size(); i++) {
            found.get(i).node.val = totals.get(i);
        }
        return root;
    }
}
