#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minimizeInconvenience(vector<vector<int>>& grid) {
        int n = grid.size();
        vector<vector<int>> dist(n, vector<int>(n, -1));
        queue<pair<int, int>> q;
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++)
                if (grid[r][c] == 1) {
                    dist[r][c] = 0;
                    q.push({r, c});
                }
        int base = 0;  // the largest distance in the grid as it stands
        while (!q.empty()) {
            int r = q.front().first, c = q.front().second;
            q.pop();
            if (dist[r][c] > base) base = dist[r][c];  // the queue hands out the nearest cells first
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++) {
                    int nr = r + dr, nc = c + dc;
                    if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] < 0) {
                        dist[nr][nc] = dist[r][c] + 1;
                        q.push({nr, nc});
                    }
                }
        }
        vector<int> rowMax(n, 0), colMax(n, 0);
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++) {
                rowMax[r] = max(rowMax[r], dist[r][c]);
                colMax[c] = max(colMax[c], dist[r][c]);
            }
        vector<vector<int>> zeros(n + 1, vector<int>(n + 1, 0));
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++)
                zeros[r + 1][c + 1] = zeros[r][c + 1] + zeros[r + 1][c] - zeros[r][c] + (grid[r][c] == 0 ? 1 : 0);
        auto feasible = [&](int limit) -> bool {
            if (limit >= base) return true;
            int rFirst = -1, rLast = -1, cFirst = -1, cLast = -1;
            for (int r = 0; r < n; r++)
                if (rowMax[r] > limit) {
                    if (rFirst < 0) rFirst = r;
                    rLast = r;
                }
            for (int c = 0; c < n; c++)
                if (colMax[c] > limit) {
                    if (cFirst < 0) cFirst = c;
                    cLast = c;
                }
            int loR = max(0, rLast - limit), hiR = min(n - 1, rFirst + limit);
            int loC = max(0, cLast - limit), hiC = min(n - 1, cFirst + limit);
            if (loR > hiR || loC > hiC) return false;
            int count = zeros[hiR + 1][hiC + 1] - zeros[loR][hiC + 1] - zeros[hiR + 1][loC] + zeros[loR][loC];
            return count > 0;
        };
        int lo = 0, hi = base;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (feasible(mid)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
