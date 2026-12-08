class Solution {
    public int maxIncreasingCells(int[][] mat) {
        int rows = mat.length, cols = mat[0].length;
        int[][] cells = new int[rows * cols][];
        int index = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) cells[index++] = new int[] {mat[r][c], r, c};
        }
        Arrays.sort(cells, (a, b) -> Integer.compare(b[0], a[0]));
        int[] rowBest = new int[rows];
        int[] colBest = new int[cols];
        int answer = 0;
        int i = 0;
        while (i < cells.length) {
            int j = i;
            while (j < cells.length && cells[j][0] == cells[i][0]) j++;
            int[] lengths = new int[j - i];
            for (int k = i; k < j; k++) {
                int r = cells[k][1], c = cells[k][2];
                lengths[k - i] = 1 + Math.max(rowBest[r], colBest[c]);
                answer = Math.max(answer, lengths[k - i]);
            }
            for (int k = i; k < j; k++) {
                int r = cells[k][1], c = cells[k][2];
                rowBest[r] = Math.max(rowBest[r], lengths[k - i]);
                colBest[c] = Math.max(colBest[c], lengths[k - i]);
            }
            i = j;
        }
        return answer;
    }
}
