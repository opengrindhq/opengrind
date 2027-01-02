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
                int value = row[c];
                int count = (int)to_string(value).size();
                widths[c] = max(widths[c], count);
            }
        }
        return widths;
    }
};
