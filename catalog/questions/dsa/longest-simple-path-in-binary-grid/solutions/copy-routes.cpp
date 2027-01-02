#include <algorithm>
#include <functional>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSimplePath(vector<vector<int>>& grid, int sx, int sy, int dx, int dy) {
        int n = grid.size(), m = grid[0].size();
        if (grid[sx][sy] == 0 || grid[dx][dy] == 0) return -1;
        int best = -1;
        int ddx[4] = {-1, 1, 0, 0}, ddy[4] = {0, 0, -1, 1};
        // The route holds every cell used so far, and its last cell is where we stand.
        function<void(const vector<pair<int, int>>&)> walk = [&](const vector<pair<int, int>>& route) {
            auto [x, y] = route.back();
            if (x == dx && y == dy) {
                int steps = (int)route.size() - 1;
                best = max(best, steps);
                return;
            }
            for (int k = 0; k < 4; k++) {
                int nx = x + ddx[k], ny = y + ddy[k];
                if (nx < 0 || nx >= n || ny < 0 || ny >= m || grid[nx][ny] == 0) continue;
                pair<int, int> cell = {nx, ny};
                if (find(route.begin(), route.end(), cell) != route.end()) continue;
                vector<pair<int, int>> longer = route;
                longer.push_back(cell);
                walk(longer);
            }
        };
        walk({{sx, sy}});
        return best;
    }
};
