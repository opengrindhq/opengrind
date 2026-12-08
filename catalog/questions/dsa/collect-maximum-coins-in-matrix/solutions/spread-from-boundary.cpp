#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCoins(vector<vector<int>>& matrix) {
        int m = matrix.size(), n = matrix[0].size();
        vector<vector<bool>> seen(m, vector<bool>(n, false));
        queue<pair<int, int>> q;
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                if (matrix[r][c] && (r == 0 || c == 0 || r == m - 1 || c == n - 1)) {
                    seen[r][c] = true;
                    q.push({r, c});
                }
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        int count = 0;
        while (!q.empty()) {
            pair<int, int> cur = q.front();
            q.pop();
            count++;
            for (int k = 0; k < 4; k++) {
                int nr = cur.first + dr[k], nc = cur.second + dc[k];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && matrix[nr][nc] && !seen[nr][nc]) {
                    seen[nr][nc] = true;
                    q.push({nr, nc});
                }
            }
        }
        return count;
    }
};
