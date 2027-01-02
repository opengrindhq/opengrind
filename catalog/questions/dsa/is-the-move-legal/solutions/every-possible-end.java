import java.util.ArrayList;
import java.util.List;

class Solution {
    public boolean checkMove(char[][] board, int rMove, int cMove, char color) {
        char other = color == 'W' ? 'B' : 'W';
        List<int[]> ends = new ArrayList<>();
        for (int r = 0; r < 8; r++) {
            for (int c = 0; c < 8; c++) {
                if (board[r][c] == color) ends.add(new int[] {r, c});
            }
        }
        for (int[] end : ends) {
            int rEnd = end[0], cEnd = end[1];
            int down = rEnd - rMove, across = cEnd - cMove;
            int far = Math.max(Math.abs(down), Math.abs(across));
            boolean straight = down == 0 || across == 0 || Math.abs(down) == Math.abs(across);
            if (!straight || far < 2) continue;
            int dr = down / far, dc = across / far;
            int gap = far - 1, filled = 0;
            for (int k = 1; k < far; k++) {
                int r = rMove + k * dr, c = cMove + k * dc;
                if (board[r][c] == other) filled++;
            }
            if (filled == gap) return true;
        }
        return false;
    }
}
