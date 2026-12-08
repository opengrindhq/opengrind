class Solution {
    public void rotateMatrixKTimes(int[][] matrix, int k) {
        int m = matrix.length, n = matrix[0].length;
        for (int t = 0; t < Math.min(m, n) / 2; t++) {
            int top = t, bottom = m - 1 - t, left = t, right = n - 1 - t;
            List<int[]> cells = new ArrayList<>();
            for (int j = left; j <= right; j++) cells.add(new int[]{top, j});
            for (int i = top + 1; i <= bottom; i++) cells.add(new int[]{i, right});
            for (int j = right - 1; j >= left; j--) cells.add(new int[]{bottom, j});
            for (int i = bottom - 1; i > top; i--) cells.add(new int[]{i, left});
            int size = cells.size();
            int shift = k % size;
            int[] vals = new int[size];
            for (int q = 0; q < size; q++) vals[q] = matrix[cells.get(q)[0]][cells.get(q)[1]];
            for (int q = 0; q < size; q++) {
                matrix[cells.get(q)[0]][cells.get(q)[1]] = vals[(q - shift + size) % size];
            }
        }
    }
}
