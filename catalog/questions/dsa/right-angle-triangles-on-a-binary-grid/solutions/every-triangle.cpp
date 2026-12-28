#include <vector>
using namespace std;

class Solution {
public:
    long long countRightTriangles(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        long long total = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 0) continue;
                vector<int> rowPartners, colPartners;
                for (int i = 0; i < n; i++) if (i != c && grid[r][i] == 1) rowPartners.push_back(i);
                for (int i = 0; i < m; i++) if (i != r && grid[i][c] == 1) colPartners.push_back(i);
                long long found = 0;  // triangles with their right angle at this cell
                for (size_t side = 0; side < rowPartners.size(); side++) {
                    for (size_t end = 0; end < colPartners.size(); end++) found++;
                }
                total += found;
            }
        }
        return total;
    }
};
