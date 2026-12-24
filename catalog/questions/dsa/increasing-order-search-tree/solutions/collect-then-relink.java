class Solution {
    public TreeNode increasingBST(TreeNode root) {
        List<TreeNode> order = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        while (!stack.isEmpty() || node != null) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            node = stack.pop();
            order.add(node);
            node = node.right;
        }
        TreeNode dummy = new TreeNode(0, null, null);
        TreeNode tail = dummy;
        for (TreeNode item : order) {
            item.left = null;
            tail.right = item;
            tail = item;
        }
        tail.right = null;
        return dummy.right;
    }
}
