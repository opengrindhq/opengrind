#include <algorithm>
#include <cstdlib>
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
        pair<int, int> start = square[0];
        if (start != make_pair(0, 0)) return false;
        for (int step = 0; step < n * n - 1; step++) {
            int nextStep = step + 1;
            int rowGap = abs(square[step].first - square[nextStep].first);
            int colGap = abs(square[step].second - square[nextStep].second);
            if (min(rowGap, colGap) != 1 || max(rowGap, colGap) != 2) return false;
        }
        return true;
    }
};
