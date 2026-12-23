import java.util.Arrays;

class Solution {
    public int[] findMissingAndRepeatedValues(int[][] grid) {
        int n = grid.length;
        int[] values = new int[n * n];
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) values[r * n + c] = grid[r][c];
        }
        Arrays.sort(values);
        int repeated = 0, missing = 0;
        int expected = 1;  // the smallest number not yet accounted for
        for (int i = 0; i < values.length; i++) {
            int value = values[i];
            if (value == expected) {
                expected++;
            } else if (value == expected - 1) {  // the number just met, again
                repeated = value;
            } else {  // the values jumped past expected, so it never comes
                missing = expected;
                expected = value + 1;
            }
        }
        if (missing == 0) missing = expected;  // nothing was skipped, so the largest number is missing
        return new int[] {repeated, missing};
    }
}
