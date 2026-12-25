#include <algorithm>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> highestPeak(vector<vector<int>>& isWater) {
        int m = isWater.size(), n = isWater[0].size();
        vector<pair<int, int>> water, land;
        vector<vector<int>> height(m, vector<int>(n, -1));
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (isWater[r][c] == 1) {
                    water.push_back({r, c});
                    height[r][c] = 0;
                } else {
                    land.push_back({r, c});
                }
            }
        }
        for (auto [r, c] : land) {
            vector<int> limits;
            for (auto [wr, wc] : water) limits.push_back(abs(r - wr) + abs(c - wc));
            height[r][c] = *min_element(limits.begin(), limits.end());  // every limit must hold, so the lowest decides
        }
        return height;
    }
};
