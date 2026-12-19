class Solution {
    public int kthSmallest(TreeNode root, int k) {
        Deque<TreeNode> pending = new ArrayDeque<>();
        TreeNode node = root;
        int seen = 0;
        while (!pending.isEmpty() || node != null) {
            while (node != null) {
                pending.push(node);
                node = node.left;
            }
            TreeNode current = pending.pop();
            seen++;
            if (seen == k) return current.val;
            node = current.right;
        }
        return -1;
    }
}
