class Solution {
    // Bit d (1 to 9) is set when digit d is already used in that row, column or box.
    private int[] rows = new int[9], cols = new int[9], boxes = new int[9];
    private char[][] grid;

    public void solveSudoku(char[][] board) {
        grid = board;
        rows = new int[9];
        cols = new int[9];
        boxes = new int[9];
        List<int[]> todo = new ArrayList<>();
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++) {
                if (board[r][c] == '.') {
                    todo.add(new int[]{r, c});
                } else {
                    int bit = 1 << (board[r][c] - '0');
                    rows[r] |= bit;
                    cols[c] |= bit;
                    boxes[3 * (r / 3) + c / 3] |= bit;
                }
            }
        fill(todo);
    }

    private int options(int r, int c) {
        return 0x3FE & ~(rows[r] | cols[c] | boxes[3 * (r / 3) + c / 3]);
    }

    private boolean fill(List<int[]> left) {
        if (left.isEmpty()) return true;
        // The blank with the fewest digits left is the most constrained one: try it first.
        int best = 0, fewest = 10;
        for (int i = 0; i < left.size(); i++) {
            int[] cell = left.get(i);
            int n = Integer.bitCount(options(cell[0], cell[1]));
            if (n < fewest) {
                fewest = n;
                best = i;
            }
        }
        Collections.swap(left, best, left.size() - 1);
        int[] cell = left.remove(left.size() - 1);
        int r = cell[0], c = cell[1];
        int mask = options(r, c);
        int b = 3 * (r / 3) + c / 3;
        for (int d = 1; d <= 9; d++) {
            int bit = 1 << d;
            if ((mask & bit) != 0) {
                grid[r][c] = (char) ('0' + d);
                rows[r] |= bit;
                cols[c] |= bit;
                boxes[b] |= bit;
                if (fill(left)) return true;
                rows[r] ^= bit;
                cols[c] ^= bit;
                boxes[b] ^= bit;
            }
        }
        grid[r][c] = '.';
        left.add(cell);
        return false;
    }
}
