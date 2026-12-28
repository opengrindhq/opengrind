#include <bitset>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasValidPath(vector<vector<char>>& grid) {
        int m = grid.size(), n = grid[0].size();
        // reach[j]: bit b is 1 when some path can have balance b at column j.
        // Before the first cell nothing is open, so only balance 0 is possible.
        vector<bitset<256>> reach(n);
        reach[0].set(0);
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                // reach[j] still holds the cell above. Join in the cell to the left.
                if (j > 0) reach[j] |= reach[j - 1];
                // An open bracket adds one to every balance: move the bits up one place.
                // A closing one moves them down, and bit 0 falls off: it would go below zero.
                if (grid[i][j] == '(') reach[j] <<= 1;
                else reach[j] >>= 1;
            }
        }
        return reach[n - 1][0];
    }
};
