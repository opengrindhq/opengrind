#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> lexSmallestPath(vector<vector<int>>& grid) {
        int n = grid.size(), m = grid[0].size();
        // ok[r][c]: can a route from (r, c) still reach the finish?
        vector<vector<bool>> ok(n, vector<bool>(m, false));
        for (int r = n - 1; r >= 0; r--) {
            for (int c = m - 1; c >= 0; c--) {
                if (grid[r][c] == 1) continue;
                bool right = c + 1 < m && ok[r][c + 1];
                bool down = r + 1 < n && ok[r + 1][c];
                if (r == n - 1 && c == m - 1) ok[r][c] = true;  // the finish reaches itself
                else ok[r][c] = right || down;
            }
        }
        vector<vector<int>> path;
        if (!ok[0][0]) {
            path.push_back({-1, -1});
            return path;
        }
        int row = 0, col = 0;
        path.push_back({0, 0});
        while (row != n - 1 || col != m - 1) {
            if (col + 1 < m && ok[row][col + 1]) col++;  // right is the smaller next cell
            else row++;
            path.push_back({row, col});
        }
        return path;
    }
};
