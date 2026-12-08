class Solution {
    public boolean isSubPath(ListNode head, TreeNode root) {
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (matches(head, node)) return true;
            // ArrayDeque rejects null, so only real children are queued.
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        return false;
    }

    private boolean matches(ListNode cur, TreeNode node) {
        if (cur == null) return true;
        if (node == null || node.val != cur.val) return false;
        return matches(cur.next, node.left) || matches(cur.next, node.right);
    }
}
