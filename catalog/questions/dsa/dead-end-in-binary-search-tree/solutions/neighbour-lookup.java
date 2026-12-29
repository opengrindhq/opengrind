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
            int below = v - 1;
            int above = v + 1;
            // A leaf of 1 has nothing on its left, since 0 is not a valid value.
            boolean leftFull = v == 1 || values.contains(below);
            if (leftFull && values.contains(above)) return true;
        }
        return false;
    }
}
