class Solution {
    private static final int MOUSE = 1;
    private static final int CAT = 2;

    private static int[] reach(String[] grid, int rows, int cols, int p, int jump) {
        int r = p / cols, c = p % cols;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        List<Integer> spots = new ArrayList<>();
        spots.add(p);
        for (int d = 0; d < 4; d++) {
            for (int step = 1; step <= jump; step++) {
                int nr = r + dr[d] * step, nc = c + dc[d] * step;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr].charAt(nc) == '#') break;
                spots.add(nr * cols + nc);
            }
        }
        int[] out = new int[spots.size()];
        for (int i = 0; i < out.length; i++) out[i] = spots.get(i);
        return out;
    }

    public boolean canMouseWin(String[] grid, int catJump, int mouseJump) {
        int rows = grid.length, cols = grid[0].length();
        int cells = rows * cols;
        int mouse = -1, cat = -1, food = -1;
        List<Integer> open = new ArrayList<>();
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                char ch = grid[r].charAt(c);
                if (ch == '#') continue;
                int p = r * cols + c;
                open.add(p);
                if (ch == 'M') mouse = p;
                else if (ch == 'C') cat = p;
                else if (ch == 'F') food = p;
            }
        }
        int[][] mouseMoves = new int[cells][];
        int[][] catMoves = new int[cells][];
        for (int p : open) {
            mouseMoves[p] = reach(grid, rows, cols, p, mouseJump);
            catMoves[p] = reach(grid, rows, cols, p, catJump);
        }
        int size = cells * cells * 2;
        int[] result = new int[size];
        int[] degree = new int[size];
        int[] queue = new int[size];
        int tail = 0;
        for (int m : open) {
            for (int c : open) {
                for (int turn = 0; turn < 2; turn++) {
                    int s = (m * cells + c) * 2 + turn;
                    if (c == m || c == food) {
                        result[s] = CAT;
                        queue[tail++] = s;
                    } else if (m == food) {
                        result[s] = MOUSE;
                        queue[tail++] = s;
                    } else {
                        degree[s] = turn == 0 ? mouseMoves[m].length : catMoves[c].length;
                    }
                }
            }
        }
        for (int head = 0; head < tail; head++) {
            int s = queue[head];
            int turn = s & 1;
            int pair = s >> 1;
            int m = pair / cells, c = pair % cells;
            int winner = result[s];
            if (turn == 1) {
                for (int m0 : mouseMoves[m]) {
                    int p = (m0 * cells + c) * 2;
                    if (result[p] != 0) continue;
                    if (winner == MOUSE) {
                        result[p] = MOUSE;
                        queue[tail++] = p;
                    } else if (--degree[p] == 0) {
                        result[p] = CAT;
                        queue[tail++] = p;
                    }
                }
            } else {
                for (int c0 : catMoves[c]) {
                    int p = (m * cells + c0) * 2 + 1;
                    if (result[p] != 0) continue;
                    if (winner == CAT) {
                        result[p] = CAT;
                        queue[tail++] = p;
                    } else if (--degree[p] == 0) {
                        result[p] = MOUSE;
                        queue[tail++] = p;
                    }
                }
            }
        }
        return result[(mouse * cells + cat) * 2] == MOUSE;
    }
}
