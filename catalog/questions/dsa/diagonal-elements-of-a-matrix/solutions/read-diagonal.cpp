#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> diagonalElements(vector<vector<int>>& grid) {
        int size = (int)min(grid.size(), grid[0].size());
        vector<int> out;
        for (int i = 0; i < size; i++) out.push_back(grid[i][i]);
        return out;
    }
};
