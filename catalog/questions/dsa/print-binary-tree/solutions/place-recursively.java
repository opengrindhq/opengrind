class Solution {
    public List<List<String>> printTree(TreeNode root) {
        int h = height(root);
        int cols = (1 << (h + 1)) - 1;
        List<List<String>> grid = new ArrayList<>();
        for (int r = 0; r <= h; r++) {
            grid.add(new ArrayList<>(Collections.nCopies(cols, "")));
        }
        place(root, 0, (1 << h) - 1, h, grid);
        return grid;
    }

    private int height(TreeNode node) {
        if (node == null) return -1;
        return 1 + Math.max(height(node.left), height(node.right));
    }

    private void place(TreeNode node, int row, int col, int h, List<List<String>> grid) {
        grid.get(row).set(col, String.valueOf(node.val));
        if (node.left == null && node.right == null) return;
        int step = 1 << (h - row - 1);
        if (node.left != null) place(node.left, row + 1, col - step, h, grid);
        if (node.right != null) place(node.right, row + 1, col + step, h, grid);
    }
}
