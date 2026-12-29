class Solution {
    public boolean isDeadEnd(TreeNode root) {
        List<Integer> leaves = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        if (root != null) stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (node.left == null && node.right == null) leaves.add(node.val);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        for (int v : leaves) {
            int below = v - 1;
            int above = v + 1;
            // Positive values start at 1, so a leaf of 1 has nothing on its left.
            boolean leftFull = v == 1;
            boolean rightFull = false;
            // Walk the whole tree again, looking for the two neighbouring values.
            stack.push(root);
            while (!stack.isEmpty()) {
                TreeNode node = stack.pop();
                if (node.val == below) leftFull = true;
                if (node.val == above) rightFull = true;
                if (node.left != null) stack.push(node.left);
                if (node.right != null) stack.push(node.right);
            }
            if (leftFull && rightFull) return true;
        }
        return false;
    }
}
