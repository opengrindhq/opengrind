#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<vector<int>>& grid) {
        int total = 0;
        for (int col = 0; col < (int)grid[0].size(); col++) {
            int below = -1;  // the value the next cell has to beat
            for (auto& row : grid) {
                int value = max(row[col], below + 1);
                total += value - row[col];
                below = value;
            }
        }
        return total;
    }
};
