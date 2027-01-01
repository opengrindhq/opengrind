#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumMinutes(vector<vector<int>>& grid) {
        const int FOREVER = 1000000000;
        const int NEVER = 2000000000;
        const int dr[4] = {1, -1, 0, 0}, dc[4] = {0, 0, 1, -1};
        int rows = grid.size(), cols = grid[0].size();

        // True for a cell inside the grid that is not a wall.
        auto open = [&](int r, int c) {
            return r >= 0 && r < rows && c >= 0 && c < cols && grid[r][c] != 2;
        };

        // fire[r][c]: the minute the fire reaches the cell if it starts now; NEVER if it never does.
        vector<vector<int>> fire(rows, vector<int>(cols, NEVER));
        vector<pair<int, int>> burning;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 1) {
                    fire[r][c] = 0;
                    burning.push_back({r, c});
                }
            }
        }
        int minute = 0;
        while (!burning.empty()) {
            minute++;
            vector<pair<int, int>> caught;
            for (auto [r, c] : burning) {
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (open(nr, nc) && fire[nr][nc] == NEVER) {
                        fire[nr][nc] = minute;
                        caught.push_back({nr, nc});
                    }
                }
            }
            burning = caught;
        }

        // Wait, then walk. Returns the minute you arrive at each cell, or -1 where you can't get in time.
        auto walk = [&](int wait) {
            vector<vector<int>> arrive(rows, vector<int>(cols, -1));
            if (wait >= fire[0][0]) return arrive; // the fire reached the start while you waited
            arrive[0][0] = wait;
            queue<pair<int, int>> q;
            q.push({0, 0});
            while (!q.empty()) {
                auto [r, c] = q.front();
                q.pop();
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (!open(nr, nc) || arrive[nr][nc] != -1) continue;
                    int minute = arrive[r][c] + 1;
                    if (nr == rows - 1 && nc == cols - 1) {
                        if (minute <= fire[nr][nc]) { // the same minute is fine at the safehouse only
                            arrive[nr][nc] = minute;
                            return arrive;
                        }
                    } else if (minute < fire[nr][nc]) {
                        arrive[nr][nc] = minute;
                        q.push({nr, nc});
                    }
                }
            }
            return arrive;
        };

        vector<vector<int>> arrive = walk(0);
        if (arrive[rows - 1][cols - 1] == -1) return -1;
        if (walk(FOREVER)[rows - 1][cols - 1] != -1) return FOREVER;
        // Waiting rows * cols minutes outlasts every fire time, so it fails just as waiting forever does.
        int low = 0, high = rows * cols;
        while (high - low > 1) {
            int middle = (low + high) / 2;
            arrive = walk(middle);
            if (arrive[rows - 1][cols - 1] != -1) {
                low = middle; // every shorter wait works too
            } else {
                high = middle; // every longer wait fails too
            }
        }
        return low;
    }
};
