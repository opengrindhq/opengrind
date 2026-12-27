class Solution {
    private static final int W = 12;

    public int maxLinesCleared(int[][] board, char piece) {
        int height = board.length;
        int[] top = new int[W];
        int[] filled = new int[height + 4];  // four empty rows above the stack
        for (int r = 0; r < height; r++) {
            for (int c = 0; c < W; c++) {
                if (board[r][c] == 1) {
                    top[c] = r + 1;
                    filled[r]++;
                }
            }
        }
        int[][] cells = baseShape(piece);
        int best = 0;
        for (int k = 0; k < 4; k++) {
            cells = turn(cells);
            best = Math.max(best, bestFor(cells, top, filled));
        }
        return best;
    }

    // Each cell is (rows up, columns right) from the piece's bottom left corner.
    private static int[][] baseShape(char piece) {
        switch (piece) {
            case 'I': return new int[][]{{0, 0}, {0, 1}, {0, 2}, {0, 3}};
            case 'O': return new int[][]{{0, 0}, {0, 1}, {1, 0}, {1, 1}};
            case 'T': return new int[][]{{0, 0}, {0, 1}, {0, 2}, {1, 1}};
            case 'L': return new int[][]{{0, 0}, {0, 1}, {0, 2}, {1, 2}};
            case 'J': return new int[][]{{0, 0}, {0, 1}, {0, 2}, {1, 0}};
            case 'S': return new int[][]{{0, 0}, {0, 1}, {1, 1}, {1, 2}};
            default: return new int[][]{{0, 1}, {0, 2}, {1, 0}, {1, 1}};
        }
    }

    private static int[][] turn(int[][] cells) {
        int[][] turned = new int[4][2];
        int minR = 1000, minC = 1000;
        for (int i = 0; i < 4; i++) {
            turned[i][0] = cells[i][1];
            turned[i][1] = -cells[i][0];
            minR = Math.min(minR, turned[i][0]);
            minC = Math.min(minC, turned[i][1]);
        }
        for (int i = 0; i < 4; i++) {
            turned[i][0] -= minR;
            turned[i][1] -= minC;
        }
        return turned;
    }

    private static int bestFor(int[][] cells, int[] top, int[] filled) {
        int span = 0;
        int[] adds = new int[4];
        for (int[] p : cells) {
            span = Math.max(span, p[1]);
            adds[p[0]]++;
        }
        int[] cleared = new int[W - span];
        for (int x = 0; x < W - span; x++) {
            int base = -1000;
            for (int[] p : cells) {
                int rest = top[x + p[1]] - p[0];
                base = Math.max(base, rest);
            }
            for (int row = 0; row < 4; row++) {
                if (filled[base + row] + adds[row] == W) cleared[x]++;
            }
        }
        int most = 0;
        for (int lines : cleared) most = Math.max(most, lines);
        return most;
    }
}
