class Solution {
    public int largestZeroSumSubmatrix(int[][] matrix) {
        int n = matrix.length, m = matrix[0].length;
        int best = 0;
        for (int top = 0; top < n; top++) {
            int[] columnSums = new int[m];
            for (int bottom = top; bottom < n; bottom++) {
                for (int c = 0; c < m; c++) columnSums[c] += matrix[bottom][c];
                int height = bottom - top + 1;
                // Running total -> how many columns were added when it first came up.
                Map<Integer, Integer> firstSeen = new HashMap<>();
                firstSeen.put(0, 0);
                int total = 0;
                for (int right = 0; right < m; right++) {
                    total += columnSums[right];
                    int added = right + 1;
                    firstSeen.putIfAbsent(total, added);
                    int first = firstSeen.get(total);
                    int width = added - first;  // 0 when the total is new
                    int area = height * width;
                    best = Math.max(best, area);
                }
            }
        }
        return best;
    }
}
