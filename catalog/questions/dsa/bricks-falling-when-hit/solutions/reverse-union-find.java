class Solution {
    private int[] parent;
    private int[] groupSize;

    public int[] hitBricks(int[][] grid, int[][] hits) {
        int rows = grid.length, cols = grid[0].length;
        int roof = rows * cols;
        parent = new int[roof + 1];
        groupSize = new int[roof + 1];
        for (int i = 0; i <= roof; i++) {
            parent[i] = i;
            groupSize[i] = 1;
        }

        // Take out every hit brick first, then join what remains into groups.
        int[][] board = new int[rows][];
        for (int r = 0; r < rows; r++) {
            board[r] = grid[r].clone();
        }
        for (int[] hit : hits) {
            board[hit[0]][hit[1]] = 0;
        }
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (board[r][c] == 1) {
                    int cell = r * cols + c;
                    if (r == 0) {
                        join(cell, roof);
                    }
                    if (r > 0 && board[r - 1][c] == 1) {
                        join(cell, cell - cols);
                    }
                    if (c > 0 && board[r][c - 1] == 1) {
                        join(cell, cell - 1);
                    }
                }
            }
        }

        // Put the hit bricks back in reverse order. The roof group's growth, less the restored brick, is what fell.
        int[] result = new int[hits.length];
        int[][] around = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        int after = groupSize[find(roof)];
        for (int i = hits.length - 1; i >= 0; i--) {
            int r = hits[i][0], c = hits[i][1];
            if (grid[r][c] == 0) {
                continue;
            }
            int before = after;
            board[r][c] = 1;
            int cell = r * cols + c;
            if (r == 0) {
                join(cell, roof);
            }
            for (int[] d : around) {
                int nr = r + d[0], nc = c + d[1];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && board[nr][nc] == 1) {
                    join(cell, nr * cols + nc);
                }
            }
            after = groupSize[find(roof)];
            result[i] = Math.max(0, after - before - 1);
        }
        return result;
    }

    private int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    private void join(int a, int b) {
        a = find(a);
        b = find(b);
        if (a == b) {
            return;
        }
        if (groupSize[a] < groupSize[b]) {
            int t = a;
            a = b;
            b = t;
        }
        parent[b] = a;
        groupSize[a] += groupSize[b];
    }
}
