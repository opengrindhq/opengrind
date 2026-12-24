class Solution {
    // Returns what is left of the tree under node: nothing, when node is a leaf.
    private TreeNode cut(TreeNode node, List<Integer> leaves) {
        if (node == null) return null;
        if (node.left == null && node.right == null) {
            leaves.add(node.val);
            return null;
        }
        node.left = cut(node.left, leaves);
        node.right = cut(node.right, leaves);
        return node;
    }

    public List<List<Integer>> findLeaves(TreeNode root) {
        List<List<Integer>> groups = new ArrayList<>();
        while (root != null) {
            List<Integer> leaves = new ArrayList<>();
            root = cut(root, leaves);
            groups.add(leaves);
        }
        return groups;
    }
}
