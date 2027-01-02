class Solution {
    public int[] findColumnWidth(int[][] grid) {
        int[] widths = new int[grid[0].length];
        for (int[] row : grid) {
            for (int c = 0; c < row.length; c++) {
                int value = row[c];
                int count = String.valueOf(value).length();
                widths[c] = Math.max(widths[c], count);
            }
        }
        return widths;
    }
}
