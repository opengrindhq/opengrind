#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> shiftGrid(vector<vector<int>>& grid, int k) {
        int m = grid.size(), n = grid[0].size();
        int total = m * n;
        int s = k % total;

        vector<int> flat;
        flat.reserve(total);
        for (auto& row : grid)
            for (int value : row) flat.push_back(value);

        vector<int> shifted(total);
        for (int p = 0; p < total; ++p) {
            int target = p + s;
            int place = target % total;
            shifted[place] = flat[p];
        }

        vector<vector<int>> out(m, vector<int>(n));
        for (int i = 0; i < m; ++i)
            for (int j = 0; j < n; ++j) out[i][j] = shifted[i * n + j];
        return out;
    }
};
