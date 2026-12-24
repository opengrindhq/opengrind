class Solution {
    public int leftmostColumn(BinaryMatrix matrix) {
        List<Integer> size = matrix.dimensions();
        int rows = size.get(0), cols = size.get(1);
        int row = 0, col = cols - 1, best = -1;
        while (row < rows && col >= 0) {
            int cell = matrix.get(row, col);
            if (cell == 1) {
                best = col;  // this column has a one, so only columns further left can beat it
                col--;
            } else {
                row++;  // everything left of a zero is zero too, so this row is done
            }
        }
        return best;
    }
}
