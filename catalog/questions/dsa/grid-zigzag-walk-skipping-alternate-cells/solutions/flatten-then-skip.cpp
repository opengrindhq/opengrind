#include <vector>
using namespace std;

class Solution {
public:
    vector<int> zigzagTraversal(vector<vector<int>>& grid) {
        vector<int> walk;
        for (int r = 0; r < (int)grid.size(); r++) {
            if (r % 2 == 0) {
                walk.insert(walk.end(), grid[r].begin(), grid[r].end());
            } else {
                walk.insert(walk.end(), grid[r].rbegin(), grid[r].rend());
            }
        }
        vector<int> kept;
        for (size_t i = 0; i < walk.size(); i += 2) {
            kept.push_back(walk[i]);
        }
        return kept;
    }
};
