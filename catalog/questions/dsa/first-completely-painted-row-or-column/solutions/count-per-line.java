class Solution {
    public int firstCompleteIndex(int[] arr, int[][] mat) {
        int m = mat.length, n = mat[0].length;
        int[] rowOf = new int[m * n + 1];
        int[] colOf = new int[m * n + 1];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                rowOf[mat[r][c]] = r;
                colOf[mat[r][c]] = c;
            }
        }
        int[] rowLeft = new int[m];
        int[] colLeft = new int[n];
        Arrays.fill(rowLeft, n);
        Arrays.fill(colLeft, m);
        for (int step = 0; step < arr.length; step++) {
            int r = rowOf[arr[step]], c = colOf[arr[step]];
            rowLeft[r]--;
            colLeft[c]--;
            if (rowLeft[r] == 0 || colLeft[c] == 0) return step;
        }
        return -1;
    }
}
