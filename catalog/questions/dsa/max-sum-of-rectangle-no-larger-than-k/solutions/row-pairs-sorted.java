class Solution {
    public int maxSumSubmatrix(int[][] matrix, int k) {
        int rows = matrix.length, cols = matrix[0].length;
        boolean found = false;
        int best = 0;
        for (int top = 0; top < rows; top++) {
            int[] sums = new int[cols];
            for (int bottom = top; bottom < rows; bottom++) {
                for (int c = 0; c < cols; c++) sums[c] += matrix[bottom][c];
                // Running totals across the columns, kept sorted.
                TreeSet<Integer> prefixes = new TreeSet<>();
                prefixes.add(0);
                int running = 0;
                for (int value : sums) {
                    running += value;
                    Integer earlier = prefixes.ceiling(running - k);
                    if (earlier != null) {
                        int candidate = running - earlier;
                        if (!found || candidate > best) {
                            best = candidate;
                            found = true;
                        }
                    }
                    prefixes.add(running);
                }
            }
        }
        return best;
    }
}
