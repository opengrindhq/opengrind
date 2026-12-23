class Solution {
    public int widthOfBinaryTree(TreeNode root) {
        int best = 0;
        List<TreeNode> row = new ArrayList<>();
        row.add(root);
        while (true) {
            List<Integer> filled = new ArrayList<>();
            for (int i = 0; i < row.size(); i++) {
                if (row.get(i) != null) filled.add(i);
            }
            if (filled.isEmpty()) return best;
            int first = filled.get(0);
            int last = filled.get(filled.size() - 1);
            int width = last - first + 1;
            best = Math.max(best, width);
            List<TreeNode> nextRow = new ArrayList<>();
            for (TreeNode node : row) {
                nextRow.add(node != null ? node.left : null);
                nextRow.add(node != null ? node.right : null);
            }
            row = nextRow;
        }
    }
}
