#include <cstdlib>
#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> diagonalGap(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<int>> answer(m, vector<int>(n, 0));
        vector<pair<int, int>> starts;
        for (int c = 0; c < n; c++) starts.push_back({0, c});
        for (int r = 1; r < m; r++) starts.push_back({r, 0});
        for (auto [r0, c0] : starts) {
            vector<pair<int, int>> cells;
            for (int r = r0, c = c0; r < m && c < n; r++, c++) cells.push_back({r, c});
            int len = cells.size();
            vector<int> above(len), below(len);
            unordered_set<int> seen;
            for (int k = 0; k < len; k++) {
                above[k] = seen.size();
                seen.insert(grid[cells[k].first][cells[k].second]);
            }
            seen.clear();
            for (int k = len - 1; k >= 0; k--) {
                below[k] = seen.size();
                seen.insert(grid[cells[k].first][cells[k].second]);
            }
            for (int k = 0; k < len; k++) {
                answer[cells[k].first][cells[k].second] = abs(above[k] - below[k]);
            }
        }
        return answer;
    }
};
