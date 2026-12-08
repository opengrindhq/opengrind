class Solution {
    private static final int[][] LINES = {{0, 1, 2}, {3, 4, 5}, {6, 7, 8}, {0, 3, 6}, {1, 4, 7}, {2, 5, 8}, {0, 4, 8}, {2, 4, 6}};

    public int[] bestMove(String[] board) {
        char[] cells = (board[0] + board[1] + board[2]).toCharArray();
        int bestScore = -2, bestPos = -1;
        for (int i = 0; i < 9; i++) {
            if (cells[i] != '_') continue;
            cells[i] = 'X';
            int score = value(cells, 'O');
            cells[i] = '_';
            if (score > bestScore) {
                bestScore = score;
                bestPos = i;
            }
        }
        return new int[]{bestScore, bestPos / 3, bestPos % 3};
    }

    private static char winner(char[] cells) {
        for (int[] l : LINES) {
            if (cells[l[0]] != '_' && cells[l[0]] == cells[l[1]] && cells[l[1]] == cells[l[2]]) return cells[l[0]];
        }
        return '_';
    }

    private static int value(char[] cells, char turn) {
        char w = winner(cells);
        if (w == 'X') return 1;
        if (w == 'O') return -1;
        boolean anyEmpty = false;
        int best = turn == 'X' ? -2 : 2;
        for (int i = 0; i < 9; i++) {
            if (cells[i] != '_') continue;
            anyEmpty = true;
            cells[i] = turn;
            int v = value(cells, turn == 'X' ? 'O' : 'X');
            cells[i] = '_';
            best = turn == 'X' ? Math.max(best, v) : Math.min(best, v);
        }
        return anyEmpty ? best : 0;
    }
}
