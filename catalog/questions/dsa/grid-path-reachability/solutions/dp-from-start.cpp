#include <vector>
using namespace std;

class Solution {
public:
    bool canReach(vector<vector<int>>& grid, int x, int y) {
        int n = grid.size();
        vector<vector<bool>> reach(n, vector<bool>(n, false));
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 0) continue;
                if (r == 0 && c == 0) reach[r][c] = true;
                else if ((r > 0 && reach[r - 1][c]) || (c > 0 && reach[r][c - 1])) reach[r][c] = true;
            }
        }
        return reach[x][y];
    }
};
