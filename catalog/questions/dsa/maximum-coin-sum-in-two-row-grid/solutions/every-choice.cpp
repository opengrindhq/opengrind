#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCoins(vector<vector<int>>& grid) {
        return bestTo(grid, static_cast<int>(grid[0].size()) - 1);
    }

private:
    // The best total from column 0 up to and including this column.
    int bestTo(const vector<vector<int>>& grid, int column) {
        if (column < 0) {
            return 0;
        }
        int coin = max(grid[0][column], grid[1][column]);
        int empty = bestTo(grid, column - 1);
        int before = bestTo(grid, column - 2);  // a coin here rules out the column before
        int taken = before + coin;
        int best = max(empty, taken);
        return best;
    }
};
