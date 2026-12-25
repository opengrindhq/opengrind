class Solution {
    public List<List<Integer>> levelOrderBottom(TreeNode root) {
        List<TreeNode> level = new ArrayList<>();
        if (root != null) {
            level.add(root);
        }
        List<List<Integer>> groups = new ArrayList<>();
        while (!level.isEmpty()) {
            List<Integer> values = new ArrayList<>();
            List<TreeNode> nextLevel = new ArrayList<>();
            // Parents are read left to right, each adding its left child before its right one,
            // so the next depth comes out left to right too.
            for (TreeNode node : level) {
                values.add(node.val);
                if (node.left != null) {
                    nextLevel.add(node.left);
                }
                if (node.right != null) {
                    nextLevel.add(node.right);
                }
            }
            groups.add(values);
            level = nextLevel;
        }
        // The groups were saved from the root down. The answer wants the deepest first.
        Collections.reverse(groups);
        return groups;
    }
}
