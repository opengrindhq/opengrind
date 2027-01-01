#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCoins(vector<vector<int>>& matrix) {
        int m = matrix.size(), n = matrix[0].size();
        vector<vector<bool>> seen(m, vector<bool>(n, false));
        std::queue<pair<int, int>> queue;
        // Every coin on the edge can be collected first, so all of them start in the queue.
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                if (matrix[r][c] && (r == 0 || c == 0 || r == m - 1 || c == n - 1)) {
                    seen[r][c] = true;
                    queue.push({r, c});
                }
        int dy[] = {1, -1, 0, 0};
        int dx[] = {0, 0, 1, -1};
        int count = 0;
        while (!queue.empty()) {
            auto [y, x] = queue.front();
            queue.pop();
            count++;
            // Coins on its four sides that aren't collected yet can be collected now.
            for (int k = 0; k < 4; k++) {
                int ny = y + dy[k], nx = x + dx[k];
                if (ny >= 0 && ny < m && nx >= 0 && nx < n && matrix[ny][nx] && !seen[ny][nx]) {
                    seen[ny][nx] = true;
                    queue.push({ny, nx});
                }
            }
        }
        return count;
    }
};
