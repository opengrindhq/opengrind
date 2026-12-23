#include <vector>

using namespace std;

class Solution {
public:
    vector<int> findPeakGrid(vector<vector<int>>& mat) {
        int m = mat.size();
        int n = mat[0].size();
        int bestRow = 0;
        int bestCol = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (mat[r][c] > mat[bestRow][bestCol]) {
                    bestRow = r;
                    bestCol = c;
                }
            }
        }
        return {bestRow, bestCol};
    }
};
