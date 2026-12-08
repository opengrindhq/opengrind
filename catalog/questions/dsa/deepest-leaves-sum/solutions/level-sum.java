class Solution {
    public int deepestLeavesSum(TreeNode root) {
        ArrayDeque<TreeNode> level = new ArrayDeque<>();
        level.add(root);
        int total = 0;
        while (!level.isEmpty()) {
            total = 0;
            int size = level.size();
            for (int i = 0; i < size; i++) {
                TreeNode node = level.poll();
                total += node.val;
                if (node.left != null) level.add(node.left);
                if (node.right != null) level.add(node.right);
            }
        }
        return total;
    }
}
