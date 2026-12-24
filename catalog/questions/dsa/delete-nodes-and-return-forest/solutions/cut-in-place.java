class Solution {
    public TreeNode[] delNodes(TreeNode root, int[] toDelete) {
        Set<Integer> deleted = new HashSet<>();
        for (int value : toDelete) deleted.add(value);
        List<TreeNode> forest = new ArrayList<>();
        TreeNode top = cut(root, deleted, forest);
        if (top != null) forest.add(top);
        return forest.toArray(new TreeNode[0]);
    }

    // Returns the node if it survives, otherwise null. Surviving children of a deleted node join the forest.
    private TreeNode cut(TreeNode node, Set<Integer> deleted, List<TreeNode> forest) {
        if (node == null) return null;
        node.left = cut(node.left, deleted, forest);
        node.right = cut(node.right, deleted, forest);
        boolean gone = deleted.contains(node.val);
        if (gone) {
            if (node.left != null) forest.add(node.left);
            if (node.right != null) forest.add(node.right);
        }
        TreeNode kept = gone ? null : node;
        return kept;
    }
}
