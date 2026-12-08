class Solution {
    public boolean isDeadEnd(TreeNode root) {
        Set<Integer> values = new HashSet<>();
        List<Integer> leaves = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        if (root != null) stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            values.add(node.val);
            if (node.left == null && node.right == null) leaves.add(node.val);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        for (int v : leaves) {
            // A leaf of 1 has nothing on its left, since 0 is not a valid value.
            boolean leftFull = v == 1 || values.contains(v - 1);
            if (leftFull && values.contains(v + 1)) return true;
        }
        return false;
    }
}
