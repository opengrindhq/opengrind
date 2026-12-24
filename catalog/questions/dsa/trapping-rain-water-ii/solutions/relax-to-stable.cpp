#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int trapRainWater(vector<vector<int>>& heightMap) {
        int rows = heightMap.size(), cols = heightMap[0].size();
        const int FAR_LEVEL = 1000000000;  // above any height
        // Border cells sit at their own height. Interior cells start at FAR_LEVEL, above any possible level.
        vector<vector<int>> level = heightMap;
        for (int r = 1; r < rows - 1; r++) {
            for (int c = 1; c < cols - 1; c++) level[r][c] = FAR_LEVEL;
        }

        bool changed = true;
        while (changed) {
            changed = false;
            for (int r = 1; r < rows - 1; r++) {
                for (int c = 1; c < cols - 1; c++) {
                    int lowestWall = min(min(level[r - 1][c], level[r + 1][c]), min(level[r][c - 1], level[r][c + 1]));
                    int newLevel = max(heightMap[r][c], lowestWall);
                    if (newLevel < level[r][c]) {
                        level[r][c] = newLevel;
                        changed = true;
                    }
                }
            }
        }

        int total = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) total += level[r][c] - heightMap[r][c];
        }
        return total;
    }
};
