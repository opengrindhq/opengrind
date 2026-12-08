#include <vector>
using namespace std;

class Solution {
public:
    int countPathsWithXorValue(vector<vector<int>>& grid, int k) {
        const long long MOD = 1000000007LL;
        int m = grid.size(), n = grid[0].size();
        // above[j][x]: paths to the cell in the row above, column j, whose XOR is x.
        vector<vector<long long>> above(n, vector<long long>(16, 0));
        for (int r = 0; r < m; r++) {
            vector<vector<long long>> current(n, vector<long long>(16, 0));
            for (int j = 0; j < n; j++) {
                int g = grid[r][j];
                if (r == 0 && j == 0) {
                    current[j][g] = 1;
                    continue;
                }
                for (int x = 0; x < 16; x++) {
                    if (r > 0) current[j][x ^ g] = (current[j][x ^ g] + above[j][x]) % MOD;
                    if (j > 0) current[j][x ^ g] = (current[j][x ^ g] + current[j - 1][x]) % MOD;
                }
            }
            above = current;
        }
        return (int)above[n - 1][k];
    }
};
