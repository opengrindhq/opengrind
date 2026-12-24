#include <vector>
using namespace std;

class NumMatrix {
public:
    NumMatrix(vector<vector<int>>& matrix, int matrixRowSize, int matrixColSize) {
        // sums[r][c] is the total of every cell above row r and left of column c; the zero border needs no special case.
        sums.assign(matrixRowSize + 1, vector<int>(matrixColSize + 1, 0));
        for (int r = 0; r < matrixRowSize; r++) {
            for (int c = 0; c < matrixColSize; c++) {
                int above = sums[r][c + 1];
                int left = sums[r + 1][c];
                int corner = sums[r][c];
                int total = matrix[r][c] + above + left - corner;
                sums[r + 1][c + 1] = total;
            }
        }
    }

    int sumRegion(int row1, int col1, int row2, int col2) {
        int bottom = row2 + 1, right = col2 + 1;
        int answer = sums[bottom][right];
        int above = sums[row1][right];
        answer -= above;
        int left = sums[bottom][col1];
        answer -= left;
        int corner = sums[row1][col1]; // above and left both held it, so it was taken away twice
        answer += corner;
        return answer;
    }

private:
    vector<vector<int>> sums;
};
