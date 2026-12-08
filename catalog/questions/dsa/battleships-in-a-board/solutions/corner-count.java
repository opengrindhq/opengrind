class Solution {
    public int countBattleships(char[][] board) {
        int count = 0;
        for (int r = 0; r < board.length; r++) {
            for (int c = 0; c < board[r].length; c++) {
                if (board[r][c] != 'X') continue;
                boolean aboveIsShip = r > 0 && board[r - 1][c] == 'X';
                boolean leftIsShip = c > 0 && board[r][c - 1] == 'X';
                if (!aboveIsShip && !leftIsShip) count++;
            }
        }
        return count;
    }
}
