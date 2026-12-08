class Solution {
    public boolean hasPathSum(TreeNode root, int targetSum) {
        if (root == null) {
            return false;
        }
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<Integer> leftovers = new ArrayDeque<>();
        nodes.push(root);
        leftovers.push(targetSum - root.val);
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            int leftover = leftovers.pop();
            if (node.left == null && node.right == null) {
                if (leftover == 0) {
                    return true;
                }
                continue;
            }
            if (node.right != null) {
                nodes.push(node.right);
                leftovers.push(leftover - node.right.val);
            }
            if (node.left != null) {
                nodes.push(node.left);
                leftovers.push(leftover - node.left.val);
            }
        }
        return false;
    }
}
