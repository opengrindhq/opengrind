#include <vector>
using namespace std;

class NumMatrix {
public:
    NumMatrix(vector<vector<int>>& matrix, int matrixRowSize, int matrixColSize) : matrix(matrix) {}

    int sumRegion(int row1, int col1, int row2, int col2) {
        int answer = 0;
        for (int r = row1; r <= row2; r++) {
            for (int c = col1; c <= col2; c++) {
                answer += matrix[r][c];
            }
        }
        return answer;
    }

private:
    vector<vector<int>> matrix;
};
