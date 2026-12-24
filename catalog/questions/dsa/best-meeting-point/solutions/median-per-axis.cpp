#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minTotalDistance(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<int> rows, cols;
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                if (grid[r][c] == 1) rows.push_back(r);
        for (int c = 0; c < n; c++)
            for (int r = 0; r < m; r++)
                if (grid[r][c] == 1) cols.push_back(c);
        int total = 0;
        for (const vector<int>& values : {rows, cols}) {
            int median = values[values.size() / 2];
            for (int v : values) {
                int walk = abs(v - median);
                total += walk;
            }
        }
        return total;
    }
};
