#include <vector>
using namespace std;

class Solution {
public:
    int countPathsWithXorValue(vector<vector<int>>& grid, int k) {
        const long long MOD = 1000000007LL;
        const int VALUES = 16;  // every number is below 16, so every XOR is too
        int m = grid.size();
        int n = grid[0].size();
        // For each column, the counts of the cell in the row above. A missing neighbour sends zeros.
        vector<vector<long long>> above(n, vector<long long>(VALUES, 0));
        for (int i = 0; i < m; i++) {
            vector<vector<long long>> row(n);
            vector<long long> left(VALUES, 0);
            for (int j = 0; j < n; j++) {
                int number = grid[i][j];
                vector<long long> counts(VALUES, 0);
                if (i == 0 && j == 0) {
                    counts[number] = 1;  // one path so far: the first cell alone
                } else {
                    for (int x = 0; x < VALUES; x++) {
                        // A path worth x here was worth `before` until this cell's number was XORed in.
                        int before = x ^ number;
                        long long fromAbove = above[j][before];
                        long long fromLeft = left[before];
                        counts[x] = (fromAbove + fromLeft) % MOD;
                    }
                }
                row[j] = counts;
                left = counts;
            }
            above = row;
        }
        return (int)above[n - 1][k];
    }
};
