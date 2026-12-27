#include <vector>
using namespace std;

class Solution {
public:
    int numberWays(vector<vector<int>>& hats) {
        const long long MOD = 1000000007LL;
        int n = hats.size();
        vector<vector<int>> likes(41);  // hat -> the people who like it
        for (int person = 0; person < n; person++)
            for (int hat : hats[person]) likes[hat].push_back(person);

        int full = (1 << n) - 1;
        // ways[mask]: ways to hand the hats seen so far to exactly the people in mask
        vector<long long> ways(full + 1, 0);
        ways[0] = 1;
        for (int hat = 1; hat <= 40; hat++) {
            if (likes[hat].empty()) continue;  // nobody can take it
            // largest first, so ways[mask] doesn't count this hat yet
            for (int mask = full; mask >= 0; mask--) {
                if (ways[mask] == 0) continue;
                for (int person : likes[hat]) {
                    if (!(mask >> person & 1)) {
                        int nxt = mask | (1 << person);
                        long long before = ways[nxt];
                        long long total = (before + ways[mask]) % MOD;
                        ways[nxt] = total;
                    }
                }
            }
        }
        return (int)ways[full];
    }
};
