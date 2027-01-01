#include <vector>
using namespace std;

class Solution {
public:
    int countAdjacentOnes(vector<vector<int>>& grid) {
        int n = grid.size(), m = grid[0].size();
        int dr[] = {-1, 1, 0, 0};
        int dc[] = {0, 0, -1, 1};
        int total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                if (grid[i][j] != 0) continue;
                for (int k = 0; k < 4; k++) {
                    int r = i + dr[k], c = j + dc[k];
                    bool inside = r >= 0 && r < n && c >= 0 && c < m;
                    if (inside && grid[r][c] == 1) total++;
                }
            }
        }
        return total;
    }
};
