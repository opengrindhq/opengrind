#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestLine(vector<vector<int>>& mat) {
        int m = mat.size(), n = mat[0].size();
        // Each table holds, for every cell, the run of ones that ends at that cell in one direction.
        vector<vector<int>> across(m, vector<int>(n, 0));
        vector<vector<int>> down(m, vector<int>(n, 0));
        vector<vector<int>> downRight(m, vector<int>(n, 0));
        vector<vector<int>> downLeft(m, vector<int>(n, 0));
        int best = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++) {
                if (mat[i][j] != 1) continue;
                across[i][j] = (j > 0 ? across[i][j - 1] : 0) + 1;
                down[i][j] = (i > 0 ? down[i - 1][j] : 0) + 1;
                downRight[i][j] = (i > 0 && j > 0 ? downRight[i - 1][j - 1] : 0) + 1;
                downLeft[i][j] = (i > 0 && j + 1 < n ? downLeft[i - 1][j + 1] : 0) + 1;
                best = max(best, max(max(across[i][j], down[i][j]), max(downRight[i][j], downLeft[i][j])));
            }
        return best;
    }
};
