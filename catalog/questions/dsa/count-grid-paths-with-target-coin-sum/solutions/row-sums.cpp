#include <vector>
using namespace std;

class Solution {
public:
    int countPaths(vector<vector<int>>& grid, int k) {
        const int MOD = 1000000007;
        int n = grid.size(), m = grid[0].size();
        vector<int> nobody(k + 1, 0);
        vector<vector<int>> aboveRow(m, vector<int>(k + 1, 0));
        for (int i = 0; i < n; i++) {
            // row[j][total] is how many paths reach cell (i, j) with exactly that many coins.
            vector<vector<int>> row(m, vector<int>(k + 1, 0));
            for (int j = 0; j < m; j++) {
                int coins = grid[i][j];
                vector<int>& boxes = row[j];
                if (i == 0 && j == 0) {
                    if (coins <= k) boxes[coins] = 1;
                    continue;
                }
                const vector<int>& above = aboveRow[j];  // all zeros in the first row
                const vector<int>& left = j > 0 ? row[j - 1] : nobody;
                // Totals above k have no box: coins are never negative, so they can't come back down.
                for (int total = coins; total <= k; total++) {
                    int before = total - coins;
                    boxes[total] = (int)(((long long)above[before] + left[before]) % MOD);
                }
            }
            aboveRow = row;
        }
        return aboveRow[m - 1][k];
    }
};
