#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCoins(vector<vector<int>>& grid) {
        // empty: the best total when the latest column has no coin; taken: when it has one.
        int empty = 0, taken = 0;
        for (size_t j = 0; j < grid[0].size(); j++) {
            int coin = max(grid[0][j], grid[1][j]);
            int nextEmpty = max(empty, taken);
            taken = empty + coin;
            empty = nextEmpty;
        }
        return max(empty, taken);
    }
};
