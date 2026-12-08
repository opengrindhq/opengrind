#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int numEnclaves(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<bool>> reached(m, vector<bool>(n, false));
        queue<pair<int, int>> q;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                bool onEdge = i == 0 || i == m - 1 || j == 0 || j == n - 1;
                if (onEdge && grid[i][j] == 1) {
                    reached[i][j] = true;
                    q.push({i, j});
                }
            }
        }
        int di[4] = {1, -1, 0, 0};
        int dj[4] = {0, 0, 1, -1};
        while (!q.empty()) {
            pair<int, int> cell = q.front();
            q.pop();
            for (int d = 0; d < 4; d++) {
                int a = cell.first + di[d], b = cell.second + dj[d];
                if (a >= 0 && a < m && b >= 0 && b < n && grid[a][b] == 1 && !reached[a][b]) {
                    reached[a][b] = true;
                    q.push({a, b});
                }
            }
        }
        int count = 0;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (grid[i][j] == 1 && !reached[i][j]) count++;
            }
        }
        return count;
    }
};
