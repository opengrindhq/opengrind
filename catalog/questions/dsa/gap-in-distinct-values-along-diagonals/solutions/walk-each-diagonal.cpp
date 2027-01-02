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
            vector<int> values;
            for (int r = r0, c = c0; r < m && c < n; r++, c++) {
                cells.push_back({r, c});
                values.push_back(grid[r][c]);
            }
            int size = values.size();

            // above[k]: how many distinct values come before cell k on this diagonal.
            vector<int> above(size);
            unordered_set<int> seen;
            for (int k = 0; k < size; k++) {
                above[k] = seen.size();
                seen.insert(values[k]);
            }

            // below[k]: how many distinct values come after it. Start again with nothing seen.
            vector<int> below(size);
            seen.clear();
            for (int j = size - 1; j >= 0; j--) {
                below[j] = seen.size();
                seen.insert(values[j]);
            }

            for (int i = 0; i < size; i++) {
                auto [r, c] = cells[i];
                answer[r][c] = abs(above[i] - below[i]);
            }
        }
        return answer;
    }
};
