class Solution {
    public int deepestLeftLeaf(TreeNode root) {
        int best = -1;
        Queue<TreeNode> nodes = new LinkedList<>();
        Queue<Boolean> lefts = new LinkedList<>();
        nodes.add(root);
        lefts.add(false);
        while (!nodes.isEmpty()) {
            int size = nodes.size();
            int levelBest = -1;
            for (int i = 0; i < size; i++) {
                TreeNode node = nodes.poll();
                boolean isLeft = lefts.poll();
                if (isLeft && node.left == null && node.right == null) {
                    levelBest = Math.max(levelBest, node.val);
                }
                if (node.left != null) {
                    nodes.add(node.left);
                    lefts.add(true);
                }
                if (node.right != null) {
                    nodes.add(node.right);
                    lefts.add(false);
                }
            }
            if (levelBest != -1) best = levelBest;
        }
        return best;
    }
}
