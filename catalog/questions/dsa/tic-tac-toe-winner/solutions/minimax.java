import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    private static final int[][] LINES = {{0, 1, 2}, {3, 4, 5}, {6, 7, 8}, {0, 3, 6}, {1, 4, 7}, {2, 5, 8}, {0, 4, 8}, {2, 4, 6}};

    public int[] bestMove(String[] board) {
        char[] cells = String.join("", board).toCharArray();
        int bestScore = -2, bestRow = -1, bestCol = -1;  // below any real score
        for (int spot = 0; spot < 9; spot++) {
            if (cells[spot] != '_') continue;
            int row = spot / 3, col = spot % 3;
            cells[spot] = 'X';
            int score = value(cells, 'O');
            cells[spot] = '_';
            // Only a higher score replaces the best, so a tie keeps the earlier square.
            if (score > bestScore) {
                bestScore = score;
                bestRow = row;
                bestCol = col;
            }
        }
        return new int[]{bestScore, bestRow, bestCol};
    }

    // The score X ends with from this board, when both players play perfectly.
    private static int value(char[] cells, char turn) {
        char won = winner(cells);
        if (won == 'X') return 1;
        if (won == 'O') return -1;
        List<Integer> replies = new ArrayList<>();
        for (int i = 0; i < 9; i++) {
            if (cells[i] != '_') continue;
            cells[i] = turn;
            replies.add(value(cells, turn == 'X' ? 'O' : 'X'));
            cells[i] = '_';
        }
        if (replies.isEmpty()) return 0;  // the board is full: a draw
        return turn == 'X' ? Collections.max(replies) : Collections.min(replies);
    }

    private static char winner(char[] cells) {
        for (int[] line : LINES) {
            char a = cells[line[0]], b = cells[line[1]], c = cells[line[2]];
            if (a != '_' && a == b && b == c) return a;
        }
        return '_';
    }
}
