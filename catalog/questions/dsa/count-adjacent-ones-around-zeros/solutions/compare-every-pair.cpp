#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countAdjacentOnes(vector<vector<int>>& grid) {
        int n = grid.size(), m = grid[0].size();
        vector<pair<int, int>> zeros, ones;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < m; c++) {
                if (grid[r][c] == 0) zeros.push_back({r, c});
                else ones.push_back({r, c});
            }
        }
        int total = 0;
        for (int i = 0; i < (int)zeros.size(); i++) {
            for (int j = 0; j < (int)ones.size(); j++) {
                auto [r1, c1] = zeros[i];
                auto [r2, c2] = ones[j];
                int down = abs(r1 - r2);
                int across = abs(c1 - c2);
                int gap = down + across;
                if (gap == 1) total++;
            }
        }
        return total;
    }
};
