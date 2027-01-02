#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minFlips(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        int row_flips = 0;
        for (int r = 0; r < m; r++) {
            const vector<int>& row = grid[r];
            vector<int> row_copy(row.rbegin(), row.rend());
            vector<int> row_differ;
            for (int i = 0; i < n; i++)
                if (row[i] != row_copy[i]) row_differ.push_back(i);
            row_flips += (int)row_differ.size() / 2;  // each wrong pair shows up at both of its places
        }
        int col_flips = 0;
        for (int c = 0; c < n; c++) {
            vector<int> col(m);
            for (int r = 0; r < m; r++) col[r] = grid[r][c];
            vector<int> col_copy(col.rbegin(), col.rend());
            vector<int> col_differ;
            for (int i = 0; i < m; i++)
                if (col[i] != col_copy[i]) col_differ.push_back(i);
            col_flips += (int)col_differ.size() / 2;
        }
        return min(row_flips, col_flips);
    }
};
