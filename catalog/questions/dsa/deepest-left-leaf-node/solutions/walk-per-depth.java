class Solution {
    // A node, the depth it sits at, and whether it is a left child.
    private record Entry(TreeNode node, int d, boolean isLeft) {}

    public int deepestLeftLeaf(TreeNode root) {
        int best = -1;
        int depth = 0;
        while (true) {
            depth++;
            int levelBest = -1;
            List<TreeNode> reached = new ArrayList<>();
            ArrayDeque<Entry> stack = new ArrayDeque<>();
            stack.push(new Entry(root, 1, false));
            while (!stack.isEmpty()) {
                Entry entry = stack.pop();
                TreeNode node = entry.node();
                int d = entry.d();
                if (d == depth) {
                    reached.add(node);
                    if (entry.isLeft() && node.left == null && node.right == null) {
                        levelBest = Math.max(levelBest, node.val);
                    }
                } else {
                    if (node.left != null) stack.push(new Entry(node.left, d + 1, true));
                    if (node.right != null) stack.push(new Entry(node.right, d + 1, false));
                }
            }
            // No node is this deep, so the walk before this one was the last useful one.
            if (reached.isEmpty()) return best;
            if (levelBest != -1) best = levelBest;
        }
    }
}
