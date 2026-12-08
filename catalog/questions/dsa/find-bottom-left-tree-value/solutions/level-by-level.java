class Solution {
    public int findBottomLeftValue(TreeNode root) {
        List<TreeNode> row = new ArrayList<>();
        row.add(root);
        while (true) {
            List<TreeNode> below = new ArrayList<>();
            for (TreeNode node : row) {
                if (node.left != null) below.add(node.left);
                if (node.right != null) below.add(node.right);
            }
            if (below.isEmpty()) return row.get(0).val;
            row = below;
        }
    }
}
