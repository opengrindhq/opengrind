#include <cstdlib>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> diagonalGap(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<int>> answer(m, vector<int>(n, 0));
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                unordered_set<int> up, down;
                for (int a = r - 1, b = c - 1; a >= 0 && b >= 0; a--, b--) up.insert(grid[a][b]);
                for (int a = r + 1, b = c + 1; a < m && b < n; a++, b++) down.insert(grid[a][b]);
                answer[r][c] = abs((int)up.size() - (int)down.size());
            }
        }
        return answer;
    }
};
