#include <vector>
using namespace std;

class Solution {
public:
    vector<int> balancedRowSubset(vector<vector<int>>& grid) {
        vector<int> firstRow(32, -1);
        vector<int> masks;
        for (int i = 0; i < (int)grid.size(); i++) {
            int mask = 0;
            for (int j = 0; j < (int)grid[i].size(); j++)
                if (grid[i][j]) mask |= 1 << j;
            if (mask == 0) return {i};
            if (firstRow[mask] < 0) {
                firstRow[mask] = i;
                masks.push_back(mask);
            }
        }
        for (int x = 0; x < (int)masks.size(); x++) {
            for (int y = x + 1; y < (int)masks.size(); y++) {
                int upper = firstRow[masks[x]];
                int lower = firstRow[masks[y]];
                int shared = masks[x] & masks[y];
                if (shared == 0) return {upper, lower};
            }
        }
        return {};
    }
};
