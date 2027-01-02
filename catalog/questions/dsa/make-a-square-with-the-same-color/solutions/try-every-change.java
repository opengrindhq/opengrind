class Solution {
    public boolean canMakeSquare(char[][] grid) {
        // These nine changes cover making no change too: a square that is already one color
        // survives a change to any cell outside it.
        for (int cell = 0; cell < 9; cell++) {
            int row = cell / 3, col = cell % 3;
            char before = grid[row][col];
            char after = before == 'B' ? 'W' : 'B';
            char[][] changed = new char[3][];
            for (int r = 0; r < 3; r++) changed[r] = grid[r].clone();
            changed[row][col] = after;
            for (int top = 0; top < 2; top++) {
                for (int left = 0; left < 2; left++) {
                    char color = changed[top][left];
                    boolean same = changed[top][left + 1] == color
                        && changed[top + 1][left] == color
                        && changed[top + 1][left + 1] == color;
                    if (same) return true;
                }
            }
        }
        return false;
    }
}
