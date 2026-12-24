#include <algorithm>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
    int best = INT_MAX;

    // running: sum of the rooms before this one; lowest: the smallest that sum has been
    void walk(const vector<vector<int>>& dungeon, int i, int j, int running, int lowest) {
        int rows = dungeon.size(), cols = dungeon[0].size();
        int total = running + dungeon[i][j];
        int low = min(lowest, total);
        int start = max(1, 1 - low);  // enough to have 1 left at the lowest point so far
        if (i == rows - 1 && j == cols - 1) {
            best = min(best, start);
            return;
        }
        string move;
        if (i + 1 < rows) {
            move = "down";
            walk(dungeon, i + 1, j, total, low);
        }
        if (j + 1 < cols) {
            move = "right";
            walk(dungeon, i, j + 1, total, low);
        }
    }

public:
    int calculateMinimumHP(vector<vector<int>>& dungeon) {
        best = INT_MAX;
        walk(dungeon, 0, 0, 0, INT_MAX);
        return best;
    }
};
