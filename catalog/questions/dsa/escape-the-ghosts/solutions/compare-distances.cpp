#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    bool escapeGhosts(vector<vector<int>>& ghosts, vector<int>& target) {
        int mine = abs(target[0]) + abs(target[1]);
        for (size_t i = 0; i < ghosts.size(); i++) {
            int dx = abs(ghosts[i][0] - target[0]);
            int dy = abs(ghosts[i][1] - target[1]);
            int theirs = dx + dy;
            if (theirs <= mine) return false;
        }
        return true;
    }
};
