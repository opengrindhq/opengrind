class Codec {
    public String serialize(TreeNode root) {
        Deque<TreeNode> stack = new ArrayDeque<>();
        if (root != null) stack.push(root);
        StringBuilder out = new StringBuilder();
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (node.right != null) stack.push(node.right);
            if (node.left != null) stack.push(node.left);
            if (out.length() > 0) out.append(' ');
            out.append(node.val);
        }
        return out.toString();
    }

    public TreeNode deserialize(String data) {
        if (data.isEmpty()) return null;
        String[] parts = data.split(" ");
        TreeNode root = new TreeNode(Integer.parseInt(parts[0]));
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        for (int i = 1; i < parts.length; i++) {
            TreeNode node = new TreeNode(Integer.parseInt(parts[i]));
            TreeNode parent = null;
            while (!stack.isEmpty() && stack.peek().val < node.val) parent = stack.pop();
            if (parent != null) parent.right = node;
            else stack.peek().left = node;
            stack.push(node);
        }
        return root;
    }
}
