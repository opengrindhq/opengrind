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
            TreeNode visited = pending.pop();
            if (found) return visited.val;
            if (visited.val == target) found = true;
            node = visited.right;
        }
        return -1;
    }
}
