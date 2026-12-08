class Solution {
    public String tictactoe(int[][] moves) {
        char[][] board = new char[3][3];
        for (int i = 0; i < moves.length; i++) {
            int row = moves[i][0], col = moves[i][1];
            char mark = (i % 2 == 0) ? 'X' : 'O';
            board[row][col] = mark;
            boolean rowWin = board[row][0] == mark && board[row][1] == mark && board[row][2] == mark;
            boolean colWin = board[0][col] == mark && board[1][col] == mark && board[2][col] == mark;
            boolean mainWin = row == col && board[0][0] == mark && board[1][1] == mark && board[2][2] == mark;
            boolean antiWin = row + col == 2 && board[0][2] == mark && board[1][1] == mark && board[2][0] == mark;
            if (rowWin || colWin || mainWin || antiWin) return mark == 'X' ? "A" : "B";
        }
        return moves.length == 9 ? "Draw" : "Pending";
    }
}
