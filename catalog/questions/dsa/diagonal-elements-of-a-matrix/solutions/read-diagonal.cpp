#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> diagonalElements(vector<vector<int>>& grid) {
        int rows = (int)grid.size();
        int cols = (int)grid[0].size();
        int size = min(rows, cols);
        vector<int> out;
        for (int i = 0; i < size; i++) out.push_back(grid[i][i]);
        return out;
    }
};
