#include <vector>
using namespace std;

class Solution {
public:
    int dieSimulator(int n, vector<int>& rollMax) {
        const long long MOD = 1000000007LL;
        // ways[f][r]: sequences so far that end in face f, rolled exactly r times in a row.
        vector<vector<long long>> ways(6);
        for (int f = 0; f < 6; f++) {
            ways[f].assign(rollMax[f] + 1, 0);
            ways[f][1] = 1;
        }
        for (int step = 1; step < n; step++) {
            long long total = 0;
            for (const auto& row : ways)
                for (long long v : row) total += v;
            total %= MOD;
            vector<vector<long long>> next(6);
            for (int f = 0; f < 6; f++) {
                int cap = rollMax[f];
                vector<long long> row(cap + 1, 0);
                long long own = 0;
                for (long long v : ways[f]) own += v;
                row[1] = ((total - own) % MOD + MOD) % MOD;
                for (int r = 2; r <= cap; r++) row[r] = ways[f][r - 1];
                next[f] = row;
            }
            ways = next;
        }
        long long result = 0;
        for (const auto& row : ways)
            for (long long v : row) result += v;
        return (int)(result % MOD);
    }
};
