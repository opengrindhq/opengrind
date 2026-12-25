class Solution {
    public boolean twoSumBsts(TreeNode root1, TreeNode root2, int target) {
        // For each value of the first tree, search the second tree for its partner.
        Deque<TreeNode> pending = new ArrayDeque<>();
        pending.push(root1);
        while (!pending.isEmpty()) {
            TreeNode node = pending.pop();
            int need = target - node.val;
            TreeNode cur = root2;
            while (cur != null && cur.val != need) cur = need < cur.val ? cur.left : cur.right;
            if (cur != null) return true;
            if (node.left != null) pending.push(node.left);
            if (node.right != null) pending.push(node.right);
        }
        return false;
    }
}
