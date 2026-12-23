class Solution {
    public List<List<Integer>> zigzagLevelOrder(TreeNode root) {
        List<List<Integer>> result = new ArrayList<>();
        List<TreeNode> level = new ArrayList<>();
        if (root != null) {
            level.add(root);
        }
        boolean leftToRight = true;
        while (!level.isEmpty()) {
            List<Integer> values = new ArrayList<>();
            for (TreeNode node : level) {
                values.add(node.val);
            }
            if (!leftToRight) {
                Collections.reverse(values);
            }
            result.add(values);
            List<TreeNode> nextLevel = new ArrayList<>();
            for (TreeNode node : level) {
                if (node.left != null) {
                    nextLevel.add(node.left);
                }
                if (node.right != null) {
                    nextLevel.add(node.right);
                }
            }
            level = nextLevel;
            leftToRight = !leftToRight;
        }
        return result;
    }
}
