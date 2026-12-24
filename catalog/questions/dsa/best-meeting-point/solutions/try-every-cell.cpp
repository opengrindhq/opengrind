#include <climits>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minTotalDistance(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<pair<int, int>> homes;
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                if (grid[r][c] == 1) homes.push_back({r, c});
        int best = INT_MAX;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                int down = 0, across = 0;
                for (auto& [hr, hc] : homes) {
                    down += abs(hr - r);
                    across += abs(hc - c);
                }
                int total = down + across;
                if (total < best) best = total;
            }
        }
        return best;
    }
};
