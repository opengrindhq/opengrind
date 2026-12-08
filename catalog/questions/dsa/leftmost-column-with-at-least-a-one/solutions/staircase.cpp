class Solution {
public:
    int leftmostColumn(BinaryMatrix& matrix) {
        vector<int> size = matrix.dimensions();
        int row = 0, col = size[1] - 1, best = -1;
        while (row < size[0] && col >= 0) {
            if (matrix.get(row, col) == 1) {
                best = col;
                col--;
            } else {
                row++;
            }
        }
        return best;
    }
};
