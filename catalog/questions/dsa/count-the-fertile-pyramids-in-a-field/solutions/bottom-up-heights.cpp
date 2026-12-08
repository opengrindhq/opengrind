#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countPyramids(vector<vector<int>>& grid) {
        vector<vector<int>> upsideDown(grid.rbegin(), grid.rend());
        return countApexes(upsideDown) + countApexes(grid);
    }

private:
    // rows run from the base outward. Padding with a zero at each end lets edge cells see barren ground.
    static int countApexes(const vector<vector<int>>& rows) {
        int width = rows[0].size();
        vector<int> below(width + 2, 0);
        int total = 0;
        for (const auto& row : rows) {
            vector<int> height(width + 2, 0);
            for (int c = 0; c < width; c++) {
                if (row[c]) {
                    height[c + 1] = 1 + min(below[c], min(below[c + 1], below[c + 2]));
                    total += height[c + 1] - 1;
                }
            }
            below = height;
        }
        return total;
    }
};
