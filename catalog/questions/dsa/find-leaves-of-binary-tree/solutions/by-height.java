class Solution {
    private List<List<Integer>> groups;

    private int height(TreeNode node) {
        if (node == null) return -1;
        int h = Math.max(height(node.left), height(node.right)) + 1;
        if (h == groups.size()) groups.add(new ArrayList<>());
        groups.get(h).add(node.val);
        return h;
    }

    public List<List<Integer>> findLeaves(TreeNode root) {
        groups = new ArrayList<>();
        height(root);
        return groups;
    }
}
