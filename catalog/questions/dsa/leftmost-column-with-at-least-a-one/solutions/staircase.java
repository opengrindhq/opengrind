class Solution {
    public int leftmostColumn(BinaryMatrix matrix) {
        List<Integer> size = matrix.dimensions();
        int row = 0, col = size.get(1) - 1, best = -1;
        while (row < size.get(0) && col >= 0) {
            if (matrix.get(row, col) == 1) {
                best = col;
                col--;
            } else {
                row++;
            }
        }
        return best;
    }
}
