#include <vector>
using namespace std;

class Solution {
public:
    bool satisfiesConditions(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        for (int j = 0; j < n; j++) {
            for (int i = 0; i < m; i++) {
                int value = grid[i][j];
                for (int k = i + 1; k < m; k++) {
                    if (value != grid[k][j]) return false;
                }
                if (j + 1 < n && value == grid[i][j + 1]) return false;
            }
        }
        return true;
    }
};
