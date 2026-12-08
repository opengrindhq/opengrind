#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> lexSmallestPath(vector<vector<int>>& grid) {
        int n = grid.size(), m = grid[0].size();
        vector<vector<bool>> ok(n, vector<bool>(m, false));
        for (int r = n - 1; r >= 0; r--) {
            for (int c = m - 1; c >= 0; c--) {
                if (grid[r][c] == 1) continue;
                if (r == n - 1 && c == m - 1) ok[r][c] = true;
                else ok[r][c] = (c + 1 < m && ok[r][c + 1]) || (r + 1 < n && ok[r + 1][c]);
            }
        }
        vector<vector<int>> path;
        if (!ok[0][0]) {
            path.push_back({-1, -1});
            return path;
        }
        int r = 0, c = 0;
        path.push_back({0, 0});
        while (r != n - 1 || c != m - 1) {
            if (c + 1 < m && ok[r][c + 1]) c++;
            else r++;
            path.push_back({r, c});
        }
        return path;
    }
};
