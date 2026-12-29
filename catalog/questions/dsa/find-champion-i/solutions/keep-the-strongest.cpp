#include <vector>
using namespace std;

class Solution {
public:
    int findChampion(vector<vector<int>>& grid) {
        int champion = 0;
        for (int team = 1; team < (int)grid.size(); team++) {
            // One cell settles this game, and the weaker of the two teams is out.
            int wins = grid[team][champion];
            if (wins == 1) champion = team;
        }
        return champion;
    }
};
