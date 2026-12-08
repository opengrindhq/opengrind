class Solution {
    public int[] findColumnWidth(int[][] grid) {
        int[] widths = new int[grid[0].length];
        for (int[] row : grid) {
            for (int c = 0; c < row.length; c++) {
                widths[c] = Math.max(widths[c], String.valueOf(row[c]).length());
            }
        }
        return widths;
    }
}
