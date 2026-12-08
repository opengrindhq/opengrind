class Solution {
    public List<Integer> postorderTraversal(TreeNode root) {
        List<Integer> result = new ArrayList<>();
        Deque<TreeNode> pending = new ArrayDeque<>();
        TreeNode node = root;
        TreeNode last = null;
        while (!pending.isEmpty() || node != null) {
            while (node != null) {
                pending.push(node);
                node = node.left;
            }
            TreeNode top = pending.peek();
            if (top.right != null && top.right != last) {
                node = top.right;
            } else {
                result.add(top.val);
                last = pending.pop();
            }
        }
        return result;
    }
}
