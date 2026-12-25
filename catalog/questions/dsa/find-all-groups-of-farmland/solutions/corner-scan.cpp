#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findFarmland(vector<vector<int>>& land) {
        int m = land.size(), n = land[0].size();
        vector<vector<int>> groups;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                bool above = false, left = false;
                if (land[r][c] != 1) continue;
                if (r > 0) above = land[r - 1][c] == 1;
                if (c > 0) left = land[r][c - 1] == 1;
                if (above || left) continue;
                int r2 = r, c2 = c;
                while (r2 + 1 < m && land[r2 + 1][c] == 1) r2++;
                while (c2 + 1 < n && land[r][c2 + 1] == 1) c2++;
                groups.push_back({r, c, r2, c2});
            }
        }
        return groups;
    }
};
