class Solution {
    private List<List<Integer>> groups;

    private int height(TreeNode node) {
        // A missing child is one below a leaf, so a leaf comes out at 0.
        if (node == null) return -1;
        int left = height(node.left);
        int right = height(node.right);
        // h: how many rounds pass before this node is a leaf.
        int h = Math.max(left, right) + 1;
        if (h == groups.size()) {
            groups.add(new ArrayList<>(List.of(node.val)));
        } else {
            groups.get(h).add(node.val);
        }
        return h;
    }

    public List<List<Integer>> findLeaves(TreeNode root) {
        groups = new ArrayList<>();
        height(root);
        return groups;
    }
}
