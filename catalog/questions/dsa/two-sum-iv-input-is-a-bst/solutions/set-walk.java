class Solution {
    public boolean findTarget(TreeNode root, int k) {
        Set<Integer> seen = new HashSet<>();
        Deque<TreeNode> pending = new ArrayDeque<>();
        if (root != null) {
            pending.push(root);
        }
        while (!pending.isEmpty()) {
            TreeNode node = pending.pop();
            if (seen.contains(k - node.val)) {
                return true;
            }
            seen.add(node.val);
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
