#include <vector>
using namespace std;

class NumMatrix {
public:
    NumMatrix(vector<vector<int>>& matrix, int matrixRowSize, int matrixColSize) {
        sums.assign(matrixRowSize + 1, vector<int>(matrixColSize + 1, 0));
        for (int r = 0; r < matrixRowSize; r++) {
            for (int c = 0; c < matrixColSize; c++) {
                sums[r + 1][c + 1] = matrix[r][c] + sums[r][c + 1] + sums[r + 1][c] - sums[r][c];
            }
        }
    }

    int sumRegion(int row1, int col1, int row2, int col2) {
        return sums[row2 + 1][col2 + 1] - sums[row1][col2 + 1] - sums[row2 + 1][col1] + sums[row1][col1];
    }

private:
    vector<vector<int>> sums;
};
