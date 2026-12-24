class Solution {
    public int sumOfLeftLeaves(TreeNode root) {
        if (root == null) {
            return 0;
        }
        int total = 0;
        // The two stacks move together: lefts says whether each node is the left child of its parent.
        // The root has no parent.
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<Boolean> lefts = new ArrayDeque<>();
        nodes.push(root);
        lefts.push(false);
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            boolean isLeft = lefts.pop();
            if (node.left == null && node.right == null) {
                if (isLeft) {
                    total += node.val;
                }
                continue;
            }
            if (node.left != null) {
                nodes.push(node.left);
                lefts.push(true);
            }
            if (node.right != null) {
                nodes.push(node.right);
                lefts.push(false);
            }
        }
        return total;
    }
}
