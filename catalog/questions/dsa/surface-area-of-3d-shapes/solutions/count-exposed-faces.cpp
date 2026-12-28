#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int surfaceArea(vector<vector<int>>& grid) {
        int n = grid.size();
        int dirs[4][2] = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        int total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                int v = grid[i][j];
                if (v == 0) {
                    continue;
                }
                total += 2;  // top and bottom
                for (auto &d : dirs) {
                    int ni = i + d[0], nj = j + d[1];
                    int neighbour = (ni >= 0 && ni < n && nj >= 0 && nj < n) ? grid[ni][nj] : 0;
                    int exposed = max(0, v - neighbour);  // the part of this wall that rises above the neighbour
                    total += exposed;
                }
            }
        }
        return total;
    }
};
