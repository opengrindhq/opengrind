#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minClimbingAbility(vector<vector<char>>& grid, int startRow, int startCol, int endRow, int endCol) {
        int rows = grid.size(), cols = grid[0].size();
        auto reachable = [&](int k) -> bool {
            vector<vector<bool>> seen(rows, vector<bool>(cols, false));
            queue<pair<int, int>> q;
            seen[startRow][startCol] = true;
            q.push({startRow, startCol});
            while (!q.empty()) {
                int r = q.front().first, c = q.front().second;
                q.pop();
                if (r == endRow && c == endCol) return true;
                int dr[4] = {1, -1, 0, 0}, dc[4] = {0, 0, 1, -1};
                for (int i = 0; i < 4; i++) {
                    int nr = r + dr[i], nc = c + dc[i];
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && grid[nr][nc] == '.') {
                        seen[nr][nc] = true;
                        q.push({nr, nc});
                    }
                }
                for (int d = 1; d <= min(k, r); d++) {
                    int nr = r - d;
                    if (!seen[nr][c] && grid[nr][c] == '.') {
                        seen[nr][c] = true;
                        q.push({nr, c});
                    }
                }
            }
            return false;
        };
        if (!reachable(rows - 1)) return -1;
        int lo = 0, hi = rows - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (reachable(mid)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
