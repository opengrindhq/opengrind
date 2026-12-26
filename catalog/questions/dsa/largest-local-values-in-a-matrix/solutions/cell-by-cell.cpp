#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> largestLocal(vector<vector<int>>& grid) {
        int n = grid.size();
        vector<vector<int>> res(n - 2, vector<int>(n - 2, 0));
        for (int r = 0; r < n - 2; r++) {
            for (int c = 0; c < n - 2; c++) {
                int mx = 0;
                for (int dr = 0; dr < 3; dr++) {
                    for (int dc = 0; dc < 3; dc++) {
                        int val = grid[r + dr][c + dc];
                        if (val > mx) {
                            mx = val;
                        }
                    }
                }
                res[r][c] = mx;
            }
        }
        return res;
    }
};
