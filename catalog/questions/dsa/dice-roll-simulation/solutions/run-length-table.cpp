#include <vector>
using namespace std;

class Solution {
public:
    int dieSimulator(int n, vector<int>& rollMax) {
        const long long MOD = 1000000007LL;
        // now[f][r] counts the sequences so far that end in face f + 1, rolled exactly r times in a row.
        vector<vector<long long>> now(6);
        for (int f = 0; f < 6; f++) {
            now[f].assign(rollMax[f] + 1, 0);
            now[f][1] = 1;
        }
        for (int roll = 2; roll <= n; roll++) {
            vector<vector<long long>> before = now;
            long long total = 0;
            for (const auto& row : before)
                for (long long v : row) total += v;
            total %= MOD;
            now.clear();
            for (int face = 1; face <= 6; face++) {
                int limit = rollMax[face - 1];
                const vector<long long>& old = before[face - 1];
                long long own = 0;
                for (long long v : old) own += v;
                vector<long long> row(limit + 1, 0);
                row[1] = ((total - own) % MOD + MOD) % MOD;  // a new run, after any other face
                for (int r = 2; r <= limit; r++) row[r] = old[r - 1];  // the same face again: its run is one longer
                now.push_back(row);
            }
        }
        long long result = 0;
        for (const auto& row : now)
            for (long long v : row) result += v;
        return (int)(result % MOD);
    }
};
