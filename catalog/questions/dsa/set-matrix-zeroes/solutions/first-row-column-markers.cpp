#include <vector>
using namespace std;

class Solution {
public:
    void setZeroes(vector<vector<int>>& matrix) {
        int m = matrix.size(), n = matrix[0].size();
        // Save the top row's and the left column's own zeros before any marker is written over them.
        bool topZero = false;
        for (int j = 0; j < n; j++) {
            if (matrix[0][j] == 0) topZero = true;
        }
        bool leftZero = false;
        for (int i = 0; i < m; i++) {
            if (matrix[i][0] == 0) leftZero = true;
        }
        // An inner zero writes a marker: 0 in its row's left cell and at its column's top.
        for (int i = 1; i < m; i++) {
            for (int j = 1; j < n; j++) {
                if (matrix[i][j] == 0) {
                    matrix[i][0] = 0;
                    matrix[0][j] = 0;
                }
            }
        }
        // Clear the inner cells by the markers alone.
        for (int i = 1; i < m; i++) {
            for (int j = 1; j < n; j++) {
                if (matrix[i][0] == 0 || matrix[0][j] == 0) {
                    matrix[i][j] = 0;
                }
            }
        }
        // The markers are read; now the top row and the left column can be cleared.
        if (topZero) {
            for (int j = 0; j < n; j++) matrix[0][j] = 0;
        }
        if (leftZero) {
            for (int i = 0; i < m; i++) matrix[i][0] = 0;
        }
    }
};
