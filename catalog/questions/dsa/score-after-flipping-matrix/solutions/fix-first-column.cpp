#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int matrixScore(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<int> flip(m);
        for (int i = 0; i < m; i++) flip[i] = grid[i][0] == 0 ? 1 : 0;
        int total = 0;
        for (int j = 0; j < n; j++) {
            int ones = 0;
            for (int i = 0; i < m; i++) ones += grid[i][j] ^ flip[i];
            ones = max(ones, m - ones);
            total += ones << (n - 1 - j);
        }
        return total;
    }
};
