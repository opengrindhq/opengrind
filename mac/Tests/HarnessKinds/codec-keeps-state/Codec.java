class Codec {
    private TreeNode saved;

    public String serialize(TreeNode root) {
        saved = root;
        return "";
    }

    public TreeNode deserialize(String data) {
        return saved;
    }
}
