class Solution {
    public boolean findTarget(TreeNode root, int k) {
        Deque<TreeNode> pending = new ArrayDeque<>();
        if (root != null) {
            pending.push(root);
        }
        while (!pending.isEmpty()) {
            TreeNode node = pending.pop();
            int partner = k - node.val;
            if (partner != node.val) {
                TreeNode cur = root;
                while (cur != null && cur.val != partner) {
                    cur = partner < cur.val ? cur.left : cur.right;
                }
                if (cur != null) {
                    return true;
                }
            }
            if (node.left != null) {
                pending.push(node.left);
            }
            if (node.right != null) {
                pending.push(node.right);
            }
        }
        return false;
    }
}
