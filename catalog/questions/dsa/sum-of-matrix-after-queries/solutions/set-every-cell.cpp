#include <vector>
using namespace std;

class Solution {
public:
    long long matrixSumQueries(int n, vector<vector<int>>& queries) {
        vector<vector<int>> grid(n, vector<int>(n, 0));
        for (auto& query : queries) {
            int kind = query[0], index = query[1], value = query[2];
            if (kind == 0) {
                for (int c = 0; c < n; c++) grid[index][c] = value;
            } else {
                for (int r = 0; r < n; r++) grid[r][index] = value;
            }
        }
        long long total = 0;
        for (auto& row : grid)
            for (int cell : row) total += cell;
        return total;
    }
};
