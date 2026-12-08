#include <vector>
using namespace std;

class Solution {
public:
    vector<int> waveOrder(vector<vector<int>>& grid) {
        vector<int> out;
        for (int i = 0; i < (int)grid.size(); i++) {
            if (i % 2 == 0) {
                out.insert(out.end(), grid[i].begin(), grid[i].end());
            } else {
                out.insert(out.end(), grid[i].rbegin(), grid[i].rend());
            }
        }
        return out;
    }
};
