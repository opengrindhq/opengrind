import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countSafeSquares(int n, int[][] knights, int[][] rooks, int[][] bishops, int[][] queens) {
        boolean[][] blocked = new boolean[n][n];
        for (int[][] group : new int[][][] {knights, rooks, bishops, queens}) {
            for (int[] p : group) blocked[p[0]][p[1]] = true;
        }
        boolean[][] attacked = new boolean[n][n];
        int[][] knightSteps = {{1, 2}, {2, 1}, {2, -1}, {1, -2}, {-1, -2}, {-2, -1}, {-2, 1}, {-1, 2}};
        for (int[] p : knights) {
            for (int[] s : knightSteps) {
                int nr = p[0] + s[0], nc = p[1] + s[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n) attacked[nr][nc] = true;
            }
        }
        int[][] straight = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        int[][] diagonal = {{1, 1}, {1, -1}, {-1, 1}, {-1, -1}};
        int[][] all = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}, {1, 1}, {1, -1}, {-1, 1}, {-1, -1}};
        int[][][] sliders = {rooks, bishops, queens};
        int[][][] directions = {straight, diagonal, all};
        for (int g = 0; g < 3; g++) {
            for (int[] p : sliders[g]) {
                for (int[] d : directions[g]) {
                    List<int[]> line = new ArrayList<>(); // the squares attacked along this line
                    int nr = p[0] + d[0], nc = p[1] + d[1];
                    while (nr >= 0 && nr < n && nc >= 0 && nc < n && !blocked[nr][nc]) {
                        line.add(new int[] {nr, nc});
                        attacked[nr][nc] = true;
                        nr += d[0];
                        nc += d[1];
                    }
                }
            }
        }
        int count = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (!blocked[r][c] && !attacked[r][c]) count++;
            }
        }
        return count;
    }
}
