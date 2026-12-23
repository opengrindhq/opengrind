#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAreaOfIsland(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size(), best = 0;
        vector<vector<bool>> seen(m, vector<bool>(n, false));
        const int dr[] = {-1, 1, 0, 0};
        const int dc[] = {0, 0, -1, 1};
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                bool fresh = grid[r][c] == 1 && !seen[r][c];  // land that no walk has reached yet
                if (!fresh) continue;
                seen[r][c] = true;
                vector<pair<int, int>> stack = {{r, c}};
                int area = 0;
                while (!stack.empty()) {
                    auto [y, x] = stack.back();
                    stack.pop_back();
                    area++;
                    for (int k = 0; k < 4; k++) {
                        int ny = y + dr[k], nx = x + dc[k];
                        if (ny >= 0 && ny < m && nx >= 0 && nx < n && grid[ny][nx] == 1 && !seen[ny][nx]) {
                            seen[ny][nx] = true;
                            stack.push_back({ny, nx});
                        }
                    }
                }
                best = max(best, area);
            }
        }
        return best;
    }
};
