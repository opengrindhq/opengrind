#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCoins(vector<vector<int>>& grid) {
        int freeSum = 0, busySum = 0;
        for (size_t j = 0; j < grid[0].size(); j++) {
            int best = max(grid[0][j], grid[1][j]);
            int nextFree = max(freeSum, busySum);
            busySum = freeSum + best;
            freeSum = nextFree;
        }
        return max(freeSum, busySum);
    }
};
