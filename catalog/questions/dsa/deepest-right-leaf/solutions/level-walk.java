class Solution {
    public int deepestRightLeaf(TreeNode tree) {
        int best = -1, bestDepth = -1;
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<int[]> info = new ArrayDeque<>();
        nodes.add(tree);
        info.add(new int[]{0, 0});
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.poll();
            int[] here = info.poll();
            int depth = here[0];
            boolean isRight = here[1] == 1;
            boolean isLeaf = node.left == null && node.right == null;
            if (isLeaf && isRight && depth >= bestDepth) {
                best = node.val;
                bestDepth = depth;
            }
            if (node.left != null) {
                nodes.add(node.left);
                info.add(new int[]{depth + 1, 0});
            }
            if (node.right != null) {
                nodes.add(node.right);
                info.add(new int[]{depth + 1, 1});
            }
        }
        return best;
    }
}
