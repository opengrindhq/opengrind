class Solution {
    public double maxAverage(TreeNode root) {
        double best = Double.NEGATIVE_INFINITY;
        Deque<TreeNode> tops = new ArrayDeque<>();
        tops.push(root);
        while (!tops.isEmpty()) {
            TreeNode top = tops.pop();
            // Add up the whole subtree under this top, from nothing.
            long total = 0;
            long count = 0;
            Deque<TreeNode> stack = new ArrayDeque<>();
            stack.push(top);
            while (!stack.isEmpty()) {
                TreeNode node = stack.pop();
                total += node.val;
                count++;
                if (node.left != null) stack.push(node.left);
                if (node.right != null) stack.push(node.right);
            }
            double average = (double) total / count;
            best = Math.max(best, average);
            if (top.right != null) tops.push(top.right);
            if (top.left != null) tops.push(top.left);
        }
        return best;
    }
}
