#include <vector>
using namespace std;

class Solution {
public:
    int oddCells(int m, int n, vector<vector<int>>& indices) {
        vector<vector<int>> grid(m, vector<int>(n, 0));
        for (auto& pick : indices) {
            int r = pick[0], c = pick[1];
            for (int j = 0; j < n; j++) grid[r][j]++;
            for (int i = 0; i < m; i++) grid[i][c]++;
        }
        int odd = 0;
        for (auto& row : grid)
            for (int value : row) odd += value % 2;
        return odd;
    }
};
