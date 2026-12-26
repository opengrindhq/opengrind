#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> onesMinusZeros(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<int>> diff(m, vector<int>(n, 0));
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                // Every cell counts its whole row and its whole column again.
                int rowOnes = 0, colOnes = 0;
                for (int k = 0; k < n; k++) rowOnes += grid[r][k];
                for (int k = 0; k < m; k++) colOnes += grid[k][c];
                int rowPart = rowOnes - (n - rowOnes);
                int colPart = colOnes - (m - colOnes);
                diff[r][c] = rowPart + colPart;
            }
        }
        return diff;
    }
};
