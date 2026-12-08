class Solution {
    public long maxMatrixSum(int[] rowMax, int[] colMax) {
        int top = 0, colTop = 0;
        for (int v : rowMax) top = Math.max(top, v);
        for (int v : colMax) colTop = Math.max(colTop, v);
        if (top != colTop) return -1;
        int[] rowCount = new int[top + 1];
        int[] colCount = new int[top + 1];
        for (int v : rowMax) rowCount[v]++;
        for (int v : colMax) colCount[v]++;
        long rowsAtLeast = rowMax.length, colsAtLeast = colMax.length, total = 0;
        for (int t = 1; t <= top; t++) {
            rowsAtLeast -= rowCount[t - 1];
            colsAtLeast -= colCount[t - 1];
            total += rowsAtLeast * colsAtLeast;
        }
        return total;
    }
}
