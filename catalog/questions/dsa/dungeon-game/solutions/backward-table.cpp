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
                int down = need[i + 1][j], right = need[i][j + 1];
                // the last room: only stay alive
                int leave = (i == rows - 1 && j == cols - 1) ? 1 : min(down, right);
                int before = leave - dungeon[i][j];  // undo what this room does
                need[i][j] = max(1, before);
            }
        }
        return need[0][0];
    }
};
