#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkValidGrid(vector<vector<int>>& grid) {
        int n = (int)grid.size();
        vector<pair<int, int>> square(n * n);  // square[step] is the (row, col) where that step happened
        for (int row = 0; row < n; row++) {
            for (int col = 0; col < n; col++) {
                square[grid[row][col]] = {row, col};
            }
        }
        if (square[0] != make_pair(0, 0)) return false;
        for (int step = 0; step + 1 < n * n; step++) {
            int dr = abs(square[step].first - square[step + 1].first);
            int dc = abs(square[step].second - square[step + 1].second);
            if (min(dr, dc) != 1 || max(dr, dc) != 2) return false;
        }
        return true;
    }
};
