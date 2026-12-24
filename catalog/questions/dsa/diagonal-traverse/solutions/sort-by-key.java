import java.util.Arrays;

class Solution {
    public int[] findDiagonalOrder(int[][] mat) {
        int m = mat.length, n = mat[0].length;
        // The key: the diagonal number, then the row, counted down the rows on odd diagonals and up them on even ones.
        int[][] cells = new int[m * n][];
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) cells[i * n + j] = new int[] {i + j, (i + j) % 2 == 1 ? i : -i, mat[i][j]};
        }
        Arrays.sort(cells, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int[] out = new int[m * n];
        for (int k = 0; k < cells.length; k++) out[k] = cells[k][2];
        return out;
    }
}
