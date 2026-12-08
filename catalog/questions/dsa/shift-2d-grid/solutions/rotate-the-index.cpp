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
            for (int v : row) flat.push_back(v);
        vector<vector<int>> out(m, vector<int>(n));
        for (int p = 0; p < total; ++p) {
            int q = (p + s) % total;
            out[q / n][q % n] = flat[p];
        }
        return out;
    }
};
