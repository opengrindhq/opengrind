class Solution {
    public boolean checkTwoChessboards(String coordinate1, String coordinate2) {
        int column = coordinate1.charAt(0) - 'a' + 1, row = coordinate1.charAt(1) - '0';
        int endColumn = coordinate2.charAt(0) - 'a' + 1, endRow = coordinate2.charAt(1) - '0';
        boolean same = true;
        while (column != endColumn || row != endRow) {
            if (column != endColumn) {
                column += column < endColumn ? 1 : -1;
            } else {
                row += row < endRow ? 1 : -1;
            }
            same = !same;  // squares that share a side never share a color
        }
        return same;
    }
}
