#include <vector>
using namespace std;

class Solution {
public:
    vector<int> waveOrder(vector<vector<int>>& grid) {
        vector<int> out;
        for (int i = 0; i < (int)grid.size(); i++) {
            int last = (int)grid[i].size() - 1;
            for (int t = 0; t <= last; t++) {
                // t counts the cells read in this row; j is the column to read.
                int j = i % 2 == 0 ? t : last - t;
                out.push_back(grid[i][j]);
            }
        }
        return out;
    }
};
