class Solution {
    public boolean validTicTacToe(String[] board) {
        String flat = board[0] + board[1] + board[2];
        int xCount = 0, oCount = 0;
        for (char c : flat.toCharArray()) {
            if (c == 'X') xCount++;
            else if (c == 'O') oCount++;
        }
        // X moves first, so X has as many marks as O, or one more.
        if (xCount != oCount && xCount != oCount + 1) return false;
        int[][] lines = {{0, 1, 2}, {3, 4, 5}, {6, 7, 8}, {0, 3, 6}, {1, 4, 7}, {2, 5, 8}, {0, 4, 8}, {2, 4, 6}};
        boolean xWins = false, oWins = false;
        for (int[] line : lines) {
            char who = flat.charAt(line[0]);
            boolean full = who != ' ' && who == flat.charAt(line[1]) && who == flat.charAt(line[2]);
            if (full) {
                if (who == 'X') xWins = true;
                else oWins = true;
            }
        }
        if (xWins && oWins) return false;
        if (xWins && xCount != oCount + 1) return false;
        if (oWins && xCount != oCount) return false;
        return true;
    }
}
