#include <vector>
using namespace std;

class Solution {
public:
    vector<int> waveOrder(vector<vector<int>>& grid) {
        vector<int> out;
        for (int i = 0; i < (int)grid.size(); i++) {
            int start = (int)out.size();  // where this row's values begin in out
            for (int j = 0; j < (int)grid[i].size(); j++) {
                int value = grid[i][j];
                int at = i % 2 == 0 ? (int)out.size() : start;
                out.insert(out.begin() + at, value);
            }
        }
        return out;
    }
};
