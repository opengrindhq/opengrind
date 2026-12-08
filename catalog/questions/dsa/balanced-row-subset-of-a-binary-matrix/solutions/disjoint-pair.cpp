#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> balancedRowSubset(vector<vector<int>>& grid) {
        vector<int> firstRow(32, -1);
        for (int i = 0; i < (int)grid.size(); i++) {
            int mask = 0;
            for (int j = 0; j < (int)grid[i].size(); j++)
                if (grid[i][j]) mask |= 1 << j;
            if (mask == 0) return {i};
            if (firstRow[mask] < 0) firstRow[mask] = i;
        }
        for (int a = 1; a < 32; a++)
            for (int b = a + 1; b < 32; b++)
                if (firstRow[a] >= 0 && firstRow[b] >= 0 && (a & b) == 0)
                    return {min(firstRow[a], firstRow[b]), max(firstRow[a], firstRow[b])};
        return {};
    }
};
