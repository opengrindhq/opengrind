class Solution {
    public int largestZeroSumSubmatrix(int[][] matrix) {
        int n = matrix.length, m = matrix[0].length;
        int best = 0;
        for (int top = 0; top < n; top++) {
            int[] columnSums = new int[m];
            for (int bottom = top; bottom < n; bottom++) {
                for (int c = 0; c < m; c++) columnSums[c] += matrix[bottom][c];
                int height = bottom - top + 1;
                Map<Integer, Integer> firstSeen = new HashMap<>();
                firstSeen.put(0, 0);
                int total = 0;
                for (int j = 0; j < m; j++) {
                    total += columnSums[j];
                    if (firstSeen.containsKey(total)) {
                        best = Math.max(best, height * (j + 1 - firstSeen.get(total)));
                    } else {
                        firstSeen.put(total, j + 1);
                    }
                }
            }
        }
        return best;
    }
}
