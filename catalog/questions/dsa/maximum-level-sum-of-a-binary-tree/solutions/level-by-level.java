class Solution {
    public int maxLevelSum(TreeNode root) {
        ArrayDeque<TreeNode> queue = new ArrayDeque<>();
        queue.add(root);
        long bestSum = 0;
        int bestLevel = 0;
        int level = 0;
        while (!queue.isEmpty()) {
            level++;
            long total = 0;
            // The queue holds this level and nothing else, so its size now is how many nodes to add.
            int size = queue.size();
            for (int i = 0; i < size; i++) {
                TreeNode node = queue.poll();
                total += node.val;
                if (node.left != null) {
                    queue.add(node.left);
                }
                if (node.right != null) {
                    queue.add(node.right);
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
