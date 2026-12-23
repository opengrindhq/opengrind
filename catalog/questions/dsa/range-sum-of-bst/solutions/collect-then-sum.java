class Solution {
    public int rangeSumBST(TreeNode root, int low, int high) {
        List<Integer> values = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        if (root != null) stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            values.add(node.val);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        int total = 0;
        for (int v : values) {
            if (low <= v && v <= high) total += v;
        }
        return total;
    }
}
