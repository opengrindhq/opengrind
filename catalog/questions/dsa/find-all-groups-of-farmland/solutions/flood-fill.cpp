#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findFarmland(vector<vector<int>>& land) {
        int m = land.size(), n = land[0].size();
        vector<vector<bool>> seen(m, vector<bool>(n, false));
        vector<vector<int>> groups;
        const int steps[4][2] = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (land[r][c] != 1 || seen[r][c]) continue;
                seen[r][c] = true;
                vector<pair<int, int>> stack = {{r, c}};
                int r1 = r, c1 = c, r2 = r, c2 = c;
                while (!stack.empty()) {
                    auto [y, x] = stack.back();
                    stack.pop_back();
                    r1 = min(r1, y); c1 = min(c1, x);
                    r2 = max(r2, y); c2 = max(c2, x);
                    for (auto& step : steps) {
                        int ny = y + step[0], nx = x + step[1];
                        if (ny >= 0 && ny < m && nx >= 0 && nx < n && land[ny][nx] == 1 && !seen[ny][nx]) {
                            seen[ny][nx] = true;
                            stack.push_back({ny, nx});
                        }
                    }
                }
                groups.push_back({r1, c1, r2, c2});
            }
        }
        return groups;
    }
};
