#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<vector<int>>& grid) {
        int total = 0;
        for (int col = 0; col < (int)grid[0].size(); col++) {
            int above = -1;  // what the cell above ended at; -1 lets the top cell stay
            for (int row = 0; row < (int)grid.size(); row++) {
                int value = grid[row][col];
                int ended = max(value, above + 1);
                int added = ended - value;
                total += added;
                above = ended;
            }
        }
        return total;
    }
};
