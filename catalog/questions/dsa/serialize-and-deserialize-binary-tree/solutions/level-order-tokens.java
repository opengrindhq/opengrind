class Codec {
    public String serialize(TreeNode root) {
        StringBuilder out = new StringBuilder();
        List<TreeNode> queue = new ArrayList<>();
        queue.add(root);
        for (int i = 0; i < queue.size(); i++) {
            TreeNode node = queue.get(i);
            if (i > 0) out.append(',');
            if (node == null) {
                out.append('#');
                continue;
            }
            out.append(node.val);
            queue.add(node.left);
            queue.add(node.right);
        }
        return out.toString();
    }

    public TreeNode deserialize(String data) {
        String[] tokens = data.split(",");
        if (tokens[0].equals("#")) return null;
        TreeNode root = new TreeNode(Integer.parseInt(tokens[0]));
        List<TreeNode> queue = new ArrayList<>();
        queue.add(root);
        int pos = 1;
        for (int i = 0; i < queue.size(); i++) {
            TreeNode node = queue.get(i);
            String left = tokens[pos++];
            if (!left.equals("#")) {
                node.left = new TreeNode(Integer.parseInt(left));
                queue.add(node.left);
            }
            String right = tokens[pos++];
            if (!right.equals("#")) {
                node.right = new TreeNode(Integer.parseInt(right));
                queue.add(node.right);
            }
        }
        return root;
    }
}
