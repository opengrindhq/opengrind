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
            node = pending.pop();
            seen++;
            if (seen == k) return node.val;
            node = node.right;
        }
        return -1;
    }
}
