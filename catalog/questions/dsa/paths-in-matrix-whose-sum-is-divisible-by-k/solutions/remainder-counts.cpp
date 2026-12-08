#include <vector>
using namespace std;

class Solution {
public:
    int numberOfPaths(vector<vector<int>>& grid, int k) {
        const long long MOD = 1000000007LL;
        int m = grid.size();
        int n = grid[0].size();
        vector<vector<long long>> above(n, vector<long long>(k, 0));
        for (int i = 0; i < m; i++) {
            vector<vector<long long>> row(n, vector<long long>(k, 0));
            vector<long long> left(k, 0);
            for (int j = 0; j < n; j++) {
                int shift = grid[i][j] % k;
                vector<long long> counts(k, 0);
                if (i == 0 && j == 0) {
                    counts[shift] = 1;
                } else {
                    if (i > 0) {
                        for (int r = 0; r < k; r++) {
                            int t = (r + shift) % k;
                            counts[t] = (counts[t] + above[j][r]) % MOD;
                        }
                    }
                    if (j > 0) {
                        for (int r = 0; r < k; r++) {
                            int t = (r + shift) % k;
                            counts[t] = (counts[t] + left[r]) % MOD;
                        }
                    }
                }
                row[j] = counts;
                left = counts;
            }
            above = row;
        }
        return (int)above[n - 1][0];
    }
};
