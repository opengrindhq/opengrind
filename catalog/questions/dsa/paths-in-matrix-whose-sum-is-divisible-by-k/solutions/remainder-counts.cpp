#include <vector>
using namespace std;

class Solution {
public:
    int numberOfPaths(vector<vector<int>>& grid, int k) {
        const long long MOD = 1000000007LL;
        int m = grid.size();
        int n = grid[0].size();
        // For each column, the counts of the cell in the row above. A missing neighbour sends zeros.
        vector<vector<long long>> above(n, vector<long long>(k, 0));
        for (int i = 0; i < m; i++) {
            vector<vector<long long>> row(n);
            vector<long long> left(k, 0);
            for (int j = 0; j < n; j++) {
                int shift = grid[i][j] % k;
                vector<long long> counts(k, 0);
                if (i == 0 && j == 0) {
                    counts[shift] = 1;  // one route so far: the first cell alone
                } else {
                    for (int r = 0; r < k; r++) {
                        // A route that leaves r here left `before` until this cell's value was added.
                        int before = (r - shift + k) % k;
                        long long fromAbove = above[j][before];
                        long long fromLeft = left[before];
                        counts[r] = (fromAbove + fromLeft) % MOD;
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
