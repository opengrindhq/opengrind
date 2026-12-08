#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestPathBinaryMatrix(vector<vector<int>>& grid) {
        int n = grid.size();
        if (grid[0][0] == 1 || grid[n - 1][n - 1] == 1) return -1;
        vector<vector<bool>> seen(n, vector<bool>(n, false));
        queue<tuple<int, int, int>> q;
        seen[0][0] = true;
        q.push(make_tuple(0, 0, 1));
        while (!q.empty()) {
            int r = get<0>(q.front());
            int c = get<1>(q.front());
            int squares = get<2>(q.front());
            q.pop();
            if (r == n - 1 && c == n - 1) return squares;
            for (int dr = -1; dr <= 1; dr++) {
                for (int dc = -1; dc <= 1; dc++) {
                    int nr = r + dr, nc = c + dc;
                    if (nr >= 0 && nr < n && nc >= 0 && nc < n && !seen[nr][nc] && grid[nr][nc] == 0) {
                        seen[nr][nc] = true;
                        q.push(make_tuple(nr, nc, squares + 1));
                    }
                }
            }
        }
        return -1;
    }
};
