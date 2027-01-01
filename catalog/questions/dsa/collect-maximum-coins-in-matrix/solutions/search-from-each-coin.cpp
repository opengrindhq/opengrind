#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCoins(vector<vector<int>>& matrix) {
        int m = matrix.size(), n = matrix[0].size();
        vector<pair<int, int>> coins;
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                if (matrix[r][c]) coins.push_back({r, c});
        int dy[] = {1, -1, 0, 0};
        int dx[] = {0, 0, 1, -1};
        int count = 0;
        for (auto [r, c] : coins) {
            // Search outward through joined coins from this one until some coin lies on the edge.
            vector<vector<bool>> seen(m, vector<bool>(n, false));
            seen[r][c] = true;
            std::queue<pair<int, int>> queue;
            queue.push({r, c});
            while (!queue.empty()) {
                auto [y, x] = queue.front();
                queue.pop();
                if (y == 0 || x == 0 || y == m - 1 || x == n - 1) {
                    count++;
                    break;
                }
                for (int k = 0; k < 4; k++) {
                    int ny = y + dy[k], nx = x + dx[k];
                    if (matrix[ny][nx] && !seen[ny][nx]) {
                        seen[ny][nx] = true;
                        queue.push({ny, nx});
                    }
                }
            }
        }
        return count;
    }
};
