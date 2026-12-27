#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int latestDayToCross(int row, int col, vector<vector<int>>& cells) {
        auto canCross = [&](int day) {
            vector<vector<bool>> flooded(row, vector<bool>(col, false));
            for (int i = 0; i < day; i++) flooded[cells[i][0] - 1][cells[i][1] - 1] = true;
            vector<vector<bool>> reached(row, vector<bool>(col, false));
            queue<pair<int, int>> q;
            for (int c = 0; c < col; c++) {
                if (!flooded[0][c]) {
                    reached[0][c] = true;
                    q.push({0, c});
                }
            }
            const int dr[4] = {1, -1, 0, 0};
            const int dc[4] = {0, 0, 1, -1};
            while (!q.empty()) {
                pair<int, int> cur = q.front();
                q.pop();
                if (cur.first == row - 1) return true;
                for (int k = 0; k < 4; k++) {
                    int nr = cur.first + dr[k], nc = cur.second + dc[k];
                    if (nr >= 0 && nr < row && nc >= 0 && nc < col && !reached[nr][nc] && !flooded[nr][nc]) {
                        reached[nr][nc] = true;
                        q.push({nr, nc});
                    }
                }
            }
            return false;
        };
        int low = 0, high = row * col;
        while (high - low > 1) {
            int mid = (low + high) / 2;
            if (canCross(mid)) low = mid;  // every earlier day crosses too
            else high = mid;  // no later day crosses either
        }
        return low;
    }
};
