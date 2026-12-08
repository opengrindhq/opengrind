#include <vector>
using namespace std;

class Solution {
public:
    int numberWays(vector<vector<int>>& hats) {
        const long long MOD = 1000000007LL;
        int n = hats.size();
        vector<vector<int>> likes(41);  // hat -> the people who like it
        for (int p = 0; p < n; p++)
            for (int hat : hats[p]) likes[hat].push_back(p);

        int full = (1 << n) - 1;
        // ways[mask]: ways to hand the hats seen so far to exactly the people in mask
        vector<long long> ways(full + 1, 0);
        ways[0] = 1;
        for (int hat = 1; hat <= 40; hat++)
            for (int mask = full; mask >= 0; mask--) {
                if (ways[mask] == 0) continue;
                for (int p : likes[hat])
                    if (!(mask >> p & 1)) {
                        int next = mask | (1 << p);
                        ways[next] = (ways[next] + ways[mask]) % MOD;
                    }
            }
        return (int)ways[full];
    }
};
