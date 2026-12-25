class Solution {
    public TreeNode bstToGst(TreeNode root) {
        List<Integer> values = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            values.add(node.val);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            int original = node.val;
            List<Integer> larger = new ArrayList<>();
            for (int v : values) {
                if (v > original) larger.add(v);
            }
            int added = 0;
            for (int v : larger) added += v;
            node.val = original + added;
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        return root;
    }
}
