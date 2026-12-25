#include <algorithm>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<vector<int>>& grid) {
        int n = grid.size();
        vector<pair<int, int>> land, water;
        vector<vector<int>> dist(n, vector<int>(n, -1));
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) {
                    land.push_back({r, c});
                    dist[r][c] = 0;
                } else {
                    water.push_back({r, c});
                }
            }
        }
        if (land.empty() || water.empty()) return -1;
        int farthest = 0;
        for (auto [r, c] : water) {
            vector<int> distances;
            for (auto [lr, lc] : land) distances.push_back(abs(r - lr) + abs(c - lc));
            dist[r][c] = *min_element(distances.begin(), distances.end());  // only the nearest land counts
            farthest = max(farthest, dist[r][c]);
        }
        return farthest;
    }
};
