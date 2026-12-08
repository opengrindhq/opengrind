#include <vector>
using namespace std;

class Solution {
public:
    int countFlips(vector<vector<int>>& matrix) {
        int n = matrix.size();
        vector<bool> zeroRow(n, false), zeroCol(n, false);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                if (matrix[i][j] == 0) { zeroRow[i] = true; zeroCol[j] = true; }
        int total = 0;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                if (matrix[i][j] == 1 && (zeroRow[i] || zeroCol[j])) total++;
        return total;
    }
};
