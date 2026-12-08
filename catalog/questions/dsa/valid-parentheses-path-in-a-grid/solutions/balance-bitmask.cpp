#include <bitset>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasValidPath(vector<vector<char>>& grid) {
        int m = grid.size(), n = grid[0].size();
        // reach[j]: bit b is set when some path can reach the cell in column j with balance b.
        vector<bitset<256>> reach(n);
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                bitset<256> incoming;
                if (i == 0 && j == 0) incoming.set(0);
                if (i > 0) incoming |= reach[j];
                if (j > 0) incoming |= reach[j - 1];
                reach[j] = grid[i][j] == '(' ? incoming << 1 : incoming >> 1;
            }
        }
        return reach[n - 1][0];
    }
};
