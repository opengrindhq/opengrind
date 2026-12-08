class Solution {
    public int maxOnesMatrix(int width, int height, int n, int limit) {
        int rowsFull = height % n, rowsBase = height / n;
        int colsFull = width % n, colsBase = width / n;
        int[][] classes = {
            {(rowsBase + 1) * (colsBase + 1), rowsFull * colsFull},
            {(rowsBase + 1) * colsBase, rowsFull * (n - colsFull)},
            {rowsBase * (colsBase + 1), (n - rowsFull) * colsFull},
            {rowsBase * colsBase, (n - rowsFull) * (n - colsFull)}
        };
        Arrays.sort(classes, (x, y) -> y[0] - x[0]);
        int total = 0, left = limit;
        for (int[] c : classes) {
            int take = Math.min(c[1], left);
            total += take * c[0];
            left -= take;
        }
        return total;
    }
}
