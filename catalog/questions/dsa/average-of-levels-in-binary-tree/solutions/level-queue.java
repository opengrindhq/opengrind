class Solution {
    public List<Double> averageOfLevels(TreeNode root) {
        List<Double> averages = new ArrayList<>();
        Queue<TreeNode> queue = new ArrayDeque<>();
        queue.add(root);
        while (!queue.isEmpty()) {
            // The queue holds one whole level and nothing else, so its length now is the level's size.
            int size = queue.size();
            double total = 0;
            for (int taken = 1; taken <= size; taken++) {
                TreeNode node = queue.poll();
                total += node.val;
                if (node.left != null) queue.add(node.left);
                if (node.right != null) queue.add(node.right);
            }
            double average = total / size;
            averages.add(average);
        }
        return averages;
    }
}
