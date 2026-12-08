class Solution {
    public int findSecondMinimumValue(TreeNode root) {
        int smallest = root.val;
        int second = -1;
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (node.val != smallest) {
                if (second == -1 || node.val < second) second = node.val;
                continue;
            }
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        return second;
    }
}
