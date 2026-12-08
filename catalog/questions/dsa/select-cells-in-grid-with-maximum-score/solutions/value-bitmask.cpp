#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScore(vector<vector<int>>& grid) {
        int rows = (int)grid.size();
        // rowsWith[v] lists the rows that hold value v, for values up to 100.
        vector<vector<int>> rowsWith(101);
        for (int r = 0; r < rows; r++) {
            set<int> seen(grid[r].begin(), grid[r].end());
            for (int v : seen) {
                rowsWith[v].push_back(r);
            }
        }
        int full = 1 << rows;
        // best[mask] is the highest score using exactly the rows in mask, or -1 if none is possible.
        vector<int> best(full, -1);
        best[0] = 0;
        for (int v = 1; v <= 100; v++) {
            if (rowsWith[v].empty()) {
                continue;
            }
            vector<int> old = best;
            for (int r : rowsWith[v]) {
                int bit = 1 << r;
                for (int mask = 0; mask < full; mask++) {
                    if ((mask & bit) || old[mask] < 0) {
                        continue;
                    }
                    best[mask | bit] = max(best[mask | bit], old[mask] + v);
                }
            }
        }
        return *max_element(best.begin(), best.end());
    }
};
