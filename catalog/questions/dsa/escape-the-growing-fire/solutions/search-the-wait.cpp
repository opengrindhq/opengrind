#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumMinutes(vector<vector<int>>& grid) {
        const int FOREVER = 1000000000;
        const int UNREACHED = 2000000000;
        int rows = grid.size(), cols = grid[0].size();

        // fire[r][c]: the minute the fire reaches the cell if it starts now.
        vector<vector<int>> fire(rows, vector<int>(cols, UNREACHED));
        queue<pair<int, int>> q;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 1) {
                    fire[r][c] = 0;
                    q.push({r, c});
                }
            }
        }
        int dr[4] = {1, -1, 0, 0}, dc[4] = {0, 0, 1, -1};
        while (!q.empty()) {
            auto [r, c] = q.front();
            q.pop();
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] != 2 && fire[nr][nc] == UNREACHED) {
                    fire[nr][nc] = fire[r][c] + 1;
                    q.push({nr, nc});
                }
            }
        }

        auto canWait = [&](long long wait) {
            if (wait >= fire[0][0]) return false;
            vector<vector<int>> steps(rows, vector<int>(cols, -1));
            steps[0][0] = 0;
            queue<pair<int, int>> walk;
            walk.push({0, 0});
            while (!walk.empty()) {
                auto [r, c] = walk.front();
                walk.pop();
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == 2 || steps[nr][nc] != -1) continue;
                    long long arrive = wait + steps[r][c] + 1;
                    if (nr == rows - 1 && nc == cols - 1) {
                        if (arrive <= fire[nr][nc]) return true;
                    } else if (arrive < fire[nr][nc]) {
                        steps[nr][nc] = steps[r][c] + 1;
                        walk.push({nr, nc});
                    }
                }
            }
            return false;
        };

        if (!canWait(0)) return -1;
        if (canWait(FOREVER)) return FOREVER;
        int low = 0, high = rows * cols;
        while (high - low > 1) {
            int middle = (low + high) / 2;
            if (canWait(middle)) {
                low = middle;
            } else {
                high = middle;
            }
        }
        return low;
    }
};
