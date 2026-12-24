#include <array>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestDistance(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        int dr[4] = {1, -1, 0, 0}, dc[4] = {0, 0, 1, -1};
        int buildings = 0;
        for (auto& row : grid) for (int value : row) if (value == 1) buildings++;
        int best = -1;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] != 0) continue;
                vector<vector<bool>> seen(m, vector<bool>(n, false));
                seen[r][c] = true;
                map<pair<int, int>, int> found;  // each building met, with its distance from (r, c)
                int total = 0;
                vector<array<int, 3>> queue;
                queue.push_back({r, c, 0});
                size_t head = 0;
                while (head < queue.size()) {
                    int x = queue[head][0], y = queue[head][1], steps = queue[head][2];
                    head++;
                    for (int k = 0; k < 4; k++) {
                        int nx = x + dr[k], ny = y + dc[k];
                        if (nx < 0 || ny < 0 || nx >= m || ny >= n) continue;
                        if (grid[nx][ny] == 1 && !found.count({nx, ny})) {
                            found[{nx, ny}] = steps + 1;  // a building is met, never walked through
                            total += steps + 1;
                        } else if (grid[nx][ny] == 0 && !seen[nx][ny]) {
                            seen[nx][ny] = true;
                            queue.push_back({nx, ny, steps + 1});
                        }
                    }
                }
                if ((int)found.size() == buildings && (best == -1 || total < best)) best = total;
            }
        }
        return best;
    }
};
