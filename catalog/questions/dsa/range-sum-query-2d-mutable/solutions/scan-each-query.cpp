#include <vector>
using namespace std;

class NumMatrix {
    vector<vector<int>> matrix;

public:
    NumMatrix(vector<vector<int>>& matrix) : matrix(matrix) {}

    void update(int row, int col, int val) {
        matrix[row][col] = val;
    }

    int sumRegion(int row1, int col1, int row2, int col2) {
        int total = 0;
        for (int i = row1; i <= row2; i++)
            for (int j = col1; j <= col2; j++)
                total += matrix[i][j];
        return total;
    }
};
