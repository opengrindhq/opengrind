class Solution {
    public boolean leafSimilar(TreeNode root1, TreeNode root2) {
        List<Integer> leaves1 = leafValues(root1);
        List<Integer> leaves2 = leafValues(root2);
        return leaves1.equals(leaves2);
    }

    // Leaves from left to right, using an explicit stack (right child pushed first).
    private List<Integer> leafValues(TreeNode root) {
        List<Integer> leaves = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        if (root != null) stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (node.left == null && node.right == null) {
                leaves.add(node.val);
                continue;
            }
            if (node.right != null) stack.push(node.right);
            if (node.left != null) stack.push(node.left);
        }
        return leaves;
    }
}
