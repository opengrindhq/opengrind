class Solution {
    // A node, and whether it is a left child.
    private record Entry(TreeNode node, boolean isLeft) {}

    public int deepestLeftLeaf(TreeNode root) {
        int best = -1;
        List<Entry> level = List.of(new Entry(root, false));
        while (!level.isEmpty()) {
            int levelBest = -1;
            List<Entry> nextLevel = new ArrayList<>();
            for (Entry entry : level) {
                TreeNode node = entry.node();
                if (entry.isLeft() && node.left == null && node.right == null) {
                    levelBest = Math.max(levelBest, node.val);
                }
                if (node.left != null) nextLevel.add(new Entry(node.left, true));
                if (node.right != null) nextLevel.add(new Entry(node.right, false));
            }
            if (levelBest != -1) best = levelBest;
            level = nextLevel;
        }
        return best;
    }
}
