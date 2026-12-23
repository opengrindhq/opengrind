#include <array>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    void fillDistances(vector<vector<int>>& rooms) {
        const int INF = 2147483647;  // an open room with no distance yet
        int m = rooms.size(), n = rooms[0].size();
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (rooms[r][c] != INF) continue;
                vector<vector<bool>> seen(m, vector<bool>(n, false));
                seen[r][c] = true;
                std::queue<array<int, 3>> queue;
                queue.push({r, c, 0});
                int nearest = INF;
                while (!queue.empty()) {
                    auto [y, x, steps] = queue.front();
                    queue.pop();
                    if (rooms[y][x] == 0) {
                        nearest = steps;
                        break;
                    }
                    for (int k = 0; k < 4; k++) {
                        int ny = y + dr[k], nx = x + dc[k];
                        if (ny >= 0 && ny < m && nx >= 0 && nx < n && rooms[ny][nx] != -1 && !seen[ny][nx]) {
                            seen[ny][nx] = true;
                            queue.push({ny, nx, steps + 1});
                        }
                    }
                }
                rooms[r][c] = nearest;
            }
        }
    }
};
