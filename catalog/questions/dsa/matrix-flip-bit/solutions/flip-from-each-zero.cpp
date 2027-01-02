#include <vector>
using namespace std;

class Solution {
    int flipFrom(vector<vector<int>>& after, int i, int j) {
        int n = after.size();
        int fresh = 0;
        for (int k = 0; k < n; k++) {
            // A 1 in the zero's row that is not flipped yet.
            if (after[i][k] == 1) { after[i][k] = 0; fresh++; }
            // A 1 in the zero's column that is not flipped yet.
            if (after[k][j] == 1) { after[k][j] = 0; fresh++; }
        }
        return fresh;
    }

public:
    int countFlips(vector<vector<int>>& matrix) {
        int n = matrix.size();
        vector<vector<int>> after = matrix;  // flip on a copy, so the original zeros stay readable
        int total = 0;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                if (matrix[i][j] == 0) total += flipFrom(after, i, j);
        return total;
    }
};
