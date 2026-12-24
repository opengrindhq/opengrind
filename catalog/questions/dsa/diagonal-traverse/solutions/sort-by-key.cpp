#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findDiagonalOrder(vector<vector<int>>& mat) {
        int m = mat.size(), n = mat[0].size();
        // The key: the diagonal number, then the row, counted down the rows on odd diagonals and up them on even ones.
        vector<array<int, 3>> cells;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) cells.push_back({i + j, (i + j) % 2 == 1 ? i : -i, mat[i][j]});
        }
        sort(cells.begin(), cells.end());
        vector<int> out;
        for (auto& cell : cells) out.push_back(cell[2]);
        return out;
    }
};
