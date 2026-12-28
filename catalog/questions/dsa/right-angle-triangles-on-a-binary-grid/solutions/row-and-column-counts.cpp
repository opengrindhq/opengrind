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
                if (grid[r][c] == 1) {
                    // Leave out the corner itself, then pair every row partner with every column partner.
                    long long rowPartners = rowCount[r] - 1;
                    long long colPartners = colCount[c] - 1;
                    long long made = rowPartners * colPartners;
                    total += made;
                }
            }
        }
        return total;
    }
};
