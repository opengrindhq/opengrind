class Solution {
    public int[] findMissingAndRepeatedValues(int[][] grid) {
        long size = (long) grid.length * grid.length;
        long total = 0, squares = 0;
        for (int[] row : grid) {
            for (int value : row) {
                total += value;
                squares += (long) value * value;
            }
        }
        long expectedTotal = size * (size + 1) / 2;
        long expectedSquares = size * (size + 1) * (2 * size + 1) / 6;
        long repeatedMinusMissing = total - expectedTotal;
        long squaresGap = squares - expectedSquares;  // (repeated - missing) * (repeated + missing)
        long repeatedPlusMissing = squaresGap / repeatedMinusMissing;  // always exact
        long repeated = (repeatedMinusMissing + repeatedPlusMissing) / 2;
        long missing = repeated - repeatedMinusMissing;
        return new int[] {(int) repeated, (int) missing};
    }
}
