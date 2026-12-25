#include <vector>
using namespace std;

class Solution {
public:
    int countServers(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<int> rows(m, 0), cols(n, 0);
        // First pass: each server adds one to its row's total and one to its column's.
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (grid[i][j] == 1) {
                    rows[i]++;
                    cols[j]++;
                }
        int total = 0;
        // Second pass: a server has company when either total is more than itself.
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (grid[i][j] == 1) {
                    int inRow = rows[i], inCol = cols[j];
                    if (inRow > 1 || inCol > 1) total++;
                }
        return total;
    }
};
