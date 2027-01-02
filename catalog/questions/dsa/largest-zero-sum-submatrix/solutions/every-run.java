class Solution {
    public int largestZeroSumSubmatrix(int[][] matrix) {
        int n = matrix.length, m = matrix[0].length;
        int best = 0;
        for (int top = 0; top < n; top++) {
            int[] columnSums = new int[m];
            for (int bottom = top; bottom < n; bottom++) {
                // columnSums[c] is the sum of column c from row top to row bottom.
                for (int c = 0; c < m; c++) columnSums[c] += matrix[bottom][c];
                int height = bottom - top + 1;
                for (int left = 0; left < m; left++) {
                    int total = 0;
                    int end = left - 1;  // the last column of the widest zero-sum run from left; none yet
                    for (int right = left; right < m; right++) {
                        total += columnSums[right];
                        if (total == 0) end = right;
                    }
                    int width = end - left + 1;  // 0 when no run was found
                    int area = height * width;
                    best = Math.max(best, area);
                }
            }
        }
        return best;
    }
}
