#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findColumnWidth(vector<vector<int>>& grid) {
        vector<int> widths(grid[0].size(), 0);
        for (const auto& row : grid) {
            for (size_t c = 0; c < row.size(); c++) {
                widths[c] = max(widths[c], (int)to_string(row[c]).size());
            }
        }
        return widths;
    }
};
