#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int islandPerimeter(vector<vector<int>>& grid) {
        vector<pair<int, int>> cells;
        for (int r = 0; r < (int)grid.size(); r++) {
            for (int c = 0; c < (int)grid[0].size(); c++) {
                if (grid[r][c] == 1) cells.push_back({r, c});
            }
        }
        int touching = 0;
        for (int i = 0; i + 1 < (int)cells.size(); i++) {
            for (int j = i + 1; j < (int)cells.size(); j++) {
                int r1 = cells[i].first, c1 = cells[i].second;
                int r2 = cells[j].first, c2 = cells[j].second;
                if (abs(r1 - r2) + abs(c1 - c2) == 1) touching++;
            }
        }
        // Each touching pair hides two sides from the outline.
        return 4 * (int)cells.size() - 2 * touching;
    }
};
