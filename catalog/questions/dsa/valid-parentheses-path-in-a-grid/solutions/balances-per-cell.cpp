#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasValidPath(vector<vector<char>>& grid) {
        int m = grid.size(), n = grid[0].size();
        // balances[i][j]: every balance some path can have after the cell at row i, column j.
        vector<vector<unordered_set<int>>> balances(m, vector<unordered_set<int>>(n));
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                unordered_set<int> arriving;
                if (i == 0 && j == 0) arriving.insert(0);
                if (i > 0) arriving.insert(balances[i - 1][j].begin(), balances[i - 1][j].end());
                if (j > 0) arriving.insert(balances[i][j - 1].begin(), balances[i][j - 1].end());
                int change = grid[i][j] == '(' ? 1 : -1;
                // A balance below zero is a path that has already failed: leave it out.
                for (int b : arriving) {
                    if (b + change >= 0) balances[i][j].insert(b + change);
                }
            }
        }
        return balances[m - 1][n - 1].count(0) > 0;
    }
};
