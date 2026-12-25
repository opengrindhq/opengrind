class Solution {
    public String tictactoe(int[][] moves) {
        int[] rows = new int[3], cols = new int[3];
        int diagonal = 0, antiDiagonal = 0;
        for (int i = 0; i < moves.length; i++) {
            int row = moves[i][0], col = moves[i][1];
            char mark = (i % 2 == 0) ? 'X' : 'O';
            int step = mark == 'X' ? 1 : -1;
            rows[row] += step;
            cols[col] += step;
            if (row == col) diagonal += step;
            if (row + col == 2) antiDiagonal += step;
            if (rows[row] == 3 || cols[col] == 3 || diagonal == 3 || antiDiagonal == 3) return "A";
            if (rows[row] == -3 || cols[col] == -3 || diagonal == -3 || antiDiagonal == -3) return "B";
        }
        return moves.length == 9 ? "Draw" : "Pending";
    }
}
