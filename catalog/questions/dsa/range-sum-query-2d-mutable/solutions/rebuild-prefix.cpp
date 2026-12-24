#include <vector>
using namespace std;

class NumMatrix {
    vector<vector<int>> matrix;
    vector<vector<int>> prefix;  // prefix[i][j] is the sum of every cell above row i and left of column j

    vector<vector<int>> build() const {
        int m = matrix.size(), n = matrix[0].size();
        vector<vector<int>> prefix(m + 1, vector<int>(n + 1, 0));
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                prefix[i + 1][j + 1] = matrix[i][j] + prefix[i][j + 1] + prefix[i + 1][j] - prefix[i][j];
        return prefix;
    }

public:
    NumMatrix(vector<vector<int>>& matrix) : matrix(matrix) {
        prefix = build();
    }

    void update(int row, int col, int val) {
        matrix[row][col] = val;
        prefix = build();
    }

    int sumRegion(int row1, int col1, int row2, int col2) {
        int answer = prefix[row2 + 1][col2 + 1];
        int above = prefix[row1][col2 + 1];
        answer -= above;
        int left = prefix[row2 + 1][col1];
        answer -= left;
        int corner = prefix[row1][col1];  // above and left both held it, so it was taken away twice
        answer += corner;
        return answer;
    }
};
