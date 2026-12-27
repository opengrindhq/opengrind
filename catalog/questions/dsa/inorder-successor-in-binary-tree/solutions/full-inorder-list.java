class Solution {
    public int inorderSuccessor(TreeNode root, int target) {
        List<Integer> order = new ArrayList<>();
        Deque<TreeNode> pending = new ArrayDeque<>();
        TreeNode node = root;
        while (!pending.isEmpty() || node != null) {
            while (node != null) {
                pending.push(node);
                node = node.left;
            }
            TreeNode visited = pending.pop();
            order.add(visited.val);
            node = visited.right;
        }
        int i = order.indexOf(target);
        return i + 1 < order.size() ? order.get(i + 1) : -1;
    }
}
