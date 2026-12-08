class Solution {
    public TreeNode[] delNodes(TreeNode root, int[] toDelete) {
        Set<Integer> delete = new HashSet<>();
        for (int v : toDelete) delete.add(v);
        List<TreeNode> forest = new ArrayList<>();
        TreeNode top = cut(root, delete, forest);
        if (top != null) forest.add(top);
        return forest.toArray(new TreeNode[0]);
    }

    private TreeNode cut(TreeNode node, Set<Integer> delete, List<TreeNode> forest) {
        if (node == null) return null;
        node.left = cut(node.left, delete, forest);
        node.right = cut(node.right, delete, forest);
        if (!delete.contains(node.val)) return node;
        if (node.left != null) forest.add(node.left);
        if (node.right != null) forest.add(node.right);
        return null;
    }
}
