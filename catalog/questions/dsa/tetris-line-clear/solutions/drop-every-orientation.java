class Solution {
    private static final int W = 12;

    public int maxLinesCleared(int[][] board, char piece) {
        int height = board.length;
        int[] top = new int[W];
        int[] filled = new int[height];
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
            best = Math.max(best, bestFor(cells, top, filled, height));
        }
        return best;
    }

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
        int[][] out = new int[4][2];
        int minR = 1000, minC = 1000;
        for (int i = 0; i < 4; i++) {
            out[i][0] = cells[i][1];
            out[i][1] = -cells[i][0];
            minR = Math.min(minR, out[i][0]);
            minC = Math.min(minC, out[i][1]);
        }
        for (int i = 0; i < 4; i++) {
            out[i][0] -= minR;
            out[i][1] -= minC;
        }
        return out;
    }

    private static int bestFor(int[][] cells, int[] top, int[] filled, int height) {
        int span = 0;
        for (int[] p : cells) span = Math.max(span, p[1]);
        int best = 0;
        for (int x = 0; x < W - span; x++) {
            int base = -1000;
            for (int[] p : cells) base = Math.max(base, top[x + p[1]] - p[0]);
            int[] added = new int[height + 4];
            for (int[] p : cells) added[base + p[0]]++;
            int lines = 0;
            for (int row = 0; row < height + 4; row++) {
                if (added[row] == 0) continue;
                int have = row < height ? filled[row] : 0;
                if (have + added[row] == W) lines++;
            }
            best = Math.max(best, lines);
        }
        return best;
    }
}
