class Codec {
    public String serialize(TreeNode root) {
        int i = 0;
        List<TreeNode> queue = new ArrayList<>();  // the queue holds nodes and gaps; out gets one token for each
        queue.add(root);
        List<String> out = new ArrayList<>();
        while (i < queue.size()) {
            TreeNode node = queue.get(i);
            i++;
            if (node == null) {
                out.add("#");
            } else {
                queue.add(node.left);
                queue.add(node.right);
                out.add(String.valueOf(node.val));
            }
        }
        return String.join(",", out);
    }

    public TreeNode deserialize(String data) {
        String[] tokens = data.split(",");
        if (tokens[0].equals("#")) return null;
        TreeNode root = new TreeNode(Integer.parseInt(tokens[0]));
        List<TreeNode> queue = new ArrayList<>();
        queue.add(root);
        int pos = 1;
        int i = 0;
        while (i < queue.size()) {
            TreeNode node = queue.get(i);
            i++;
            String left = tokens[pos];
            pos++;
            if (!left.equals("#")) {
                node.left = new TreeNode(Integer.parseInt(left));
                queue.add(node.left);
            }
            String right = tokens[pos];
            pos++;
            if (!right.equals("#")) {
                node.right = new TreeNode(Integer.parseInt(right));
                queue.add(node.right);
            }
        }
        return root;
    }
}
