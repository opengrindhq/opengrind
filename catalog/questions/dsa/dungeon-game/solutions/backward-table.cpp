#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int calculateMinimumHP(vector<vector<int>>& dungeon) {
        int rows = dungeon.size(), cols = dungeon[0].size();
        // need[i][j]: least health on arriving at room (i, j) that still gets the hero to the end alive
        vector<vector<int>> need(rows + 1, vector<int>(cols + 1, INT_MAX));
        for (int i = rows - 1; i >= 0; i--) {
            for (int j = cols - 1; j >= 0; j--) {
                int leave = (i == rows - 1 && j == cols - 1) ? 1 : min(need[i + 1][j], need[i][j + 1]);
                need[i][j] = max(1, leave - dungeon[i][j]);
            }
        }
        return need[0][0];
    }
};
