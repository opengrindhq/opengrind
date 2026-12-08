#include <vector>
using namespace std;

class Solution {
public:
    long long countRightTriangles(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<long long> rowCount(m, 0), colCount(n, 0);
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                rowCount[r] += grid[r][c];
                colCount[c] += grid[r][c];
            }
        }
        long long total = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                // A one is a corner: its row partners and column partners pair up freely.
                if (grid[r][c]) total += (rowCount[r] - 1) * (colCount[c] - 1);
            }
        }
        return total;
    }
};
