class Solution {
    public int maxLevelSum(TreeNode root) {
        ArrayDeque<TreeNode> frontier = new ArrayDeque<>();
        frontier.add(root);
        long bestSum = 0;
        int bestLevel = 0;
        int level = 0;
        while (!frontier.isEmpty()) {
            level++;
            long total = 0;
            int size = frontier.size();
            for (int i = 0; i < size; i++) {
                TreeNode node = frontier.poll();
                total += node.val;
                if (node.left != null) {
                    frontier.add(node.left);
                }
                if (node.right != null) {
                    frontier.add(node.right);
                }
            }
            if (bestLevel == 0 || total > bestSum) {
                bestSum = total;
                bestLevel = level;
            }
        }
        return bestLevel;
    }
}
