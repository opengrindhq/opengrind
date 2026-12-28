#include <vector>
using namespace std;

class Solution {
public:
    vector<int> flipQueries(int m, int n, vector<vector<int>>& queries) {
        // Row 0 and column 0 are unused, so an index from a query is an index here.
        vector<vector<int>> grid(m + 1, vector<int>(n + 1, 0));
        vector<int> out;
        for (auto& q : queries) {
            int kind = q[0], axis = q[1], idx = q[2];
            if (kind == 1) {
                if (axis == 0) {
                    for (int c = 1; c <= n; c++) grid[idx][c] ^= 1;
                } else {
                    for (int r = 1; r <= m; r++) grid[r][idx] ^= 1;
                }
            } else {
                int zeros = 0;
                if (axis == 0) {
                    for (int c = 1; c <= n; c++) zeros += grid[idx][c] == 0;
                } else {
                    for (int r = 1; r <= m; r++) zeros += grid[r][idx] == 0;
                }
                out.push_back(zeros);
            }
        }
        return out;
    }
};
