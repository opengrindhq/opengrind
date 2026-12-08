class Codec {
    public String serialize(TreeNode root) {
        List<String> out = new ArrayList<>();
        write(root, out);
        return String.join(",", out);
    }

    private void write(TreeNode n, List<String> out) {
        if (n == null) {
            out.add("#");
            return;
        }
        out.add(String.valueOf(n.val));
        write(n.left, out);
        write(n.right, out);
    }

    public TreeNode deserialize(String data) {
        return read(new ArrayDeque<>(Arrays.asList(data.split(","))));
    }

    private TreeNode read(Deque<String> items) {
        String v = items.poll();
        if (v.equals("#")) return null;
        TreeNode n = new TreeNode(Integer.parseInt(v));
        n.left = read(items);
        n.right = read(items);
        return n;
    }
}
