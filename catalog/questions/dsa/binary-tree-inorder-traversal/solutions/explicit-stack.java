class Solution {
    public List<Integer> inorderTraversal(TreeNode root) {
        List<Integer> result = new ArrayList<>();
        Deque<TreeNode> pending = new ArrayDeque<>();
        TreeNode node = root;
        while (!pending.isEmpty() || node != null) {
            while (node != null) {
                pending.push(node);
                node = node.left;
            }
            TreeNode top = pending.pop();
            result.add(top.val);
            node = top.right;
        }
        return result;
    }
}
