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
        // Insert each value by walking down from the root. Correct, but a long path costs a walk each time.
        if (data.isEmpty()) return null;
        String[] parts = data.split(" ");
        int[] values = new int[parts.length];
        for (int i = 0; i < parts.length; i++) values[i] = Integer.parseInt(parts[i]);
        TreeNode root = null;
        for (int v : values) {
            if (root == null) {
                root = new TreeNode(v);
                continue;
            }
            TreeNode cur = root;
            while (true) {
                if (v < cur.val) {
                    if (cur.left == null) {
                        cur.left = new TreeNode(v);
                        break;
                    }
                    cur = cur.left;
                } else {
                    if (cur.right == null) {
                        cur.right = new TreeNode(v);
                        break;
                    }
                    cur = cur.right;
                }
            }
        }
        return root;
    }
}
