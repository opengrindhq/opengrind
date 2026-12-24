import java.util.*;

class Solution {
    private int m;
    private char[][] fine;
    private boolean[][] seen;

    private List<int[]> flood(int si, int sj) {
        int[] dx = {1, -1, 0, 0}, dy = {0, 0, 1, -1};
        seen[si][sj] = true;
        List<int[]> filled = new ArrayList<>();
        filled.add(new int[]{si, sj});
        // The list grows while the loop walks it, so every square that joins has its own four sides looked at.
        for (int next = 0; next < filled.size(); next++) {
            int[] square = filled.get(next);
            int x = square[0], y = square[1];
            for (int d = 0; d < 4; d++) {
                int nx = x + dx[d], ny = y + dy[d];
                if (nx >= 0 && nx < m && ny >= 0 && ny < m && fine[nx][ny] == ' ' && !seen[nx][ny]) {
                    seen[nx][ny] = true;
                    filled.add(new int[]{nx, ny});
                }
            }
        }
        return filled;
    }

    public int regionsBySlashes(String[] grid) {
        int n = grid.length;
        m = 3 * n;
        // Each cell becomes a 3 by 3 block of small squares. A line fills one diagonal of its block with wall.
        fine = new char[m][m];
        for (char[] row : fine) Arrays.fill(row, ' ');
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                char c = grid[i].charAt(j);
                if (c == ' ') continue;
                for (int k = 0; k < 3; k++) {
                    fine[3 * i + k][3 * j + (c == '/' ? 2 - k : k)] = c;
                }
            }
        }

        seen = new boolean[m][m];
        int regions = 0;
        for (int si = 0; si < m; si++) {
            for (int sj = 0; sj < m; sj++) {
                if (!seen[si][sj] && fine[si][sj] == ' ') {
                    regions++;
                    flood(si, sj);
                }
            }
        }
        return regions;
    }
}
