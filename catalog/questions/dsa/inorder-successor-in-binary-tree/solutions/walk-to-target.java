class Solution {
    public int inorderSuccessor(TreeNode root, int target) {
        Deque<TreeNode> pending = new ArrayDeque<>();
        TreeNode node = root;
        boolean found = false;
        while (!pending.isEmpty() || node != null) {
            while (node != null) {
                pending.push(node);
                node = node.left;
            }
            node = pending.pop();
            if (found) return node.val;
            if (node.val == target) found = true;
            node = node.right;
        }
        return -1;
    }
}
