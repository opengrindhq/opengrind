class Solution {
    public int[] findMissingAndRepeatedValues(int[][] grid) {
        int size = grid.length * grid.length;
        int[] counts = new int[size + 1];  // counts[0] is never used
        for (int[] row : grid) {
            for (int value : row) counts[value]++;
        }
        int repeated = 0, missing = 0;
        for (int value = 1; value <= size; value++) {
            if (counts[value] == 2) {
                repeated = value;
            } else if (counts[value] == 0) {
                missing = value;
            }
        }
        return new int[] {repeated, missing};
    }
}
