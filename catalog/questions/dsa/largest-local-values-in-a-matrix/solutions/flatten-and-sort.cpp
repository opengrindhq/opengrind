#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> largestLocal(vector<vector<int>>& grid) {
        int n = grid.size();
        vector<vector<int>> res(n - 2, vector<int>(n - 2, 0));
        for (int r = 0; r < n - 2; r++) {
            for (int c = 0; c < n - 2; c++) {
                vector<int> cells;
                for (int dr = 0; dr < 3; dr++) {
                    for (int dc = 0; dc < 3; dc++) {
                        cells.push_back(grid[r + dr][c + dc]);
                    }
                }
                sort(cells.begin(), cells.end());
                res[r][c] = cells.back();
            }
        }
        return res;
    }
};
