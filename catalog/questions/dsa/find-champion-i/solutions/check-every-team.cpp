#include <vector>
using namespace std;

class Solution {
public:
    int findChampion(vector<vector<int>>& grid) {
        int n = grid.size();
        for (int team = 0; team < n; team++) {
            // Go down the team's column until a stronger team turns up.
            int beatenBy = -1;
            for (int other = 0; other < n; other++) {
                if (grid[other][team] == 1) {
                    beatenBy = other;
                    break;
                }
            }
            if (beatenBy == -1) return team;
        }
        return -1;
    }
};
