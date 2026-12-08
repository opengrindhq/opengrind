#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> onesMinusZeros(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<int> rowOnes(m, 0), colOnes(n, 0);
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                rowOnes[r] += grid[r][c];
                colOnes[c] += grid[r][c];
            }
        }
        vector<vector<int>> diff(m, vector<int>(n, 0));
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                diff[r][c] = rowOnes[r] + colOnes[c] - (n - rowOnes[r]) - (m - colOnes[c]);
            }
        }
        return diff;
    }
};
