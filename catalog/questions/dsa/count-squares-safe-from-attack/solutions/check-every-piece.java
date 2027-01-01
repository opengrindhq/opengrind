import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countSafeSquares(int n, int[][] knights, int[][] rooks, int[][] bishops, int[][] queens) {
        char[] kinds = {'N', 'R', 'B', 'Q'};
        int[][][] groups = {knights, rooks, bishops, queens};
        List<int[]> pieces = new ArrayList<>();
        boolean[][] occupied = new boolean[n][n];
        for (int g = 0; g < 4; g++) {
            for (int[] p : groups[g]) {
                pieces.add(new int[] {p[0], p[1], kinds[g]});
                occupied[p[0]][p[1]] = true;
            }
        }
        int count = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (occupied[r][c]) continue;
                List<int[]> attackers = new ArrayList<>();
                for (int[] piece : pieces) {
                    int pr = piece[0], pc = piece[1], kind = piece[2];
                    int down = r - pr, across = c - pc;
                    if (kind == 'N') {
                        if (Math.abs(down * across) == 2) attackers.add(piece);
                        continue;
                    }
                    boolean straight = down == 0 || across == 0;
                    boolean diagonal = Math.abs(down) == Math.abs(across);
                    if (!((straight && kind != 'B') || (diagonal && kind != 'R'))) continue;
                    // One step from the piece towards the square. Any piece met before the square blocks the attack.
                    int dr = Integer.signum(down), dc = Integer.signum(across);
                    int nr = pr + dr, nc = pc + dc;
                    while ((nr != r || nc != c) && !occupied[nr][nc]) {
                        nr += dr;
                        nc += dc;
                    }
                    if (nr == r && nc == c) attackers.add(piece);
                }
                if (attackers.isEmpty()) count++;
            }
        }
        return count;
    }
}
