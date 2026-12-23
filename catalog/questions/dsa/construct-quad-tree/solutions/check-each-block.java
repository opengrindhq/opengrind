class Solution {
    public Node construct(int[][] grid) {
        return build(grid, 0, 0, grid.length);
    }

    private boolean scan(int[][] grid, int r, int c, int size) {
        int first = grid[r][c];
        for (int i = r; i < r + size; i++) {
            for (int j = c; j < c + size; j++) {
                if (grid[i][j] != first) return false;
            }
        }
        return true;
    }

    private Node build(int[][] grid, int r, int c, int size) {
        boolean uniform = scan(grid, r, c, size);
        if (uniform) return new Node(grid[r][c] == 1, true);
        int h = size / 2;
        Node tl = build(grid, r, c, h);
        Node tr = build(grid, r, c + h, h);
        Node bl = build(grid, r + h, c, h);
        Node br = build(grid, r + h, c + h, h);
        return new Node(false, false, tl, tr, bl, br);
    }
}
