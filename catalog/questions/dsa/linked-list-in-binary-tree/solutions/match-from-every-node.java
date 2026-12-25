class Solution {
    public boolean isSubPath(ListNode head, TreeNode root) {
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode start = stack.pop();
            if (matches(head, start)) return true;
            // ArrayDeque rejects null, so only real children are queued.
            if (start.left != null) stack.push(start.left);
            if (start.right != null) stack.push(start.right);
        }
        return false;
    }

    private boolean matches(ListNode cur, TreeNode node) {
        if (cur == null) return true;
        if (node == null || node.val != cur.val) return false;
        return matches(cur.next, node.left) || matches(cur.next, node.right);
    }
}
