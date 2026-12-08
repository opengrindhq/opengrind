#include <vector>
using namespace std;

class Solution {
public:
    int findChampion(vector<vector<int>>& grid) {
        int champion = 0;
        for (int team = 1; team < (int)grid.size(); team++) {
            if (grid[team][champion] == 1) champion = team;
        }
        return champion;
    }
};
