class Solution {
    public List<List<Integer>> levelOrderBottom(TreeNode root) {
        List<List<Integer>> levels = new ArrayList<>();
        List<TreeNode> frontier = new ArrayList<>();
        if (root != null) {
            frontier.add(root);
        }
        while (!frontier.isEmpty()) {
            List<Integer> values = new ArrayList<>();
            List<TreeNode> next = new ArrayList<>();
            for (TreeNode node : frontier) {
                values.add(node.val);
                if (node.left != null) {
                    next.add(node.left);
                }
                if (node.right != null) {
                    next.add(node.right);
                }
            }
            levels.add(values);
            frontier = next;
        }
        Collections.reverse(levels);
        return levels;
    }
}
