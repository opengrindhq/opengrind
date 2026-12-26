class Solution {
    private boolean[][] grid;

    public Node logicalOr(Node tree1, Node tree2) {
        int side = 1 << Math.max(height(tree1), height(tree2));
        grid = new boolean[side][side];
        paint(tree1, side, 0, 0);
        paint(tree2, side, 0, 0);
        return build(0, 0, side);
    }

    private static int height(Node node) {
        if (node.isLeaf) return 0;
        return 1 + Math.max(Math.max(height(node.topLeft), height(node.topRight)),
                Math.max(height(node.bottomLeft), height(node.bottomRight)));
    }

    private void paint(Node node, int size, int row, int col) {
        if (node.isLeaf) {
            if (node.val) {
                for (int r = row; r < row + size; r++)
                    for (int c = col; c < col + size; c++) grid[r][c] = true;
            }
            return;
        }
        int half = size / 2;
        paint(node.topLeft, half, row, col);
        paint(node.topRight, half, row, col + half);
        paint(node.bottomLeft, half, row + half, col);
        paint(node.bottomRight, half, row + half, col + half);
    }

    private Node build(int row, int col, int size) {
        boolean value = grid[row][col];
        boolean uniform = true;
        for (int r = row; r < row + size && uniform; r++)
            for (int c = col; c < col + size && uniform; c++) uniform = grid[r][c] == value;
        if (uniform) return new Node(value, true);
        int half = size / 2;
        return new Node(false, false, build(row, col, half), build(row, col + half, half),
                build(row + half, col, half), build(row + half, col + half, half));
    }
}
