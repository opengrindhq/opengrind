class Solution {
    public void rotateMatrixKTimes(int[][] matrix, int k) {
        int m = matrix.length, n = matrix[0].length;
        for (int turn = 1; turn <= k; turn++) {
            for (int ring = 0; ring < Math.min(m, n) / 2; ring++) {
                int top = ring, bottom = m - 1 - ring, left = ring, right = n - 1 - ring;
                List<int[]> cells = new ArrayList<>();
                for (int j = left; j <= right; j++) cells.add(new int[]{top, j});
                for (int i = top + 1; i <= bottom; i++) cells.add(new int[]{i, right});
                for (int j = right - 1; j >= left; j--) cells.add(new int[]{bottom, j});
                for (int i = bottom - 1; i > top; i--) cells.add(new int[]{i, left});
                int size = cells.size();
                int[] vals = new int[size];
                for (int q = 0; q < size; q++) vals[q] = matrix[cells.get(q)[0]][cells.get(q)[1]];
                for (int q = 0; q < size; q++) {
                    int i = cells.get(q)[0], j = cells.get(q)[1];
                    matrix[i][j] = vals[(q - 1 + size) % size];
                }
            }
        }
    }
}
