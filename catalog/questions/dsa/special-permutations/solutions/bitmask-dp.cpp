#include <vector>
using namespace std;

class Solution {
public:
    int specialPerm(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = (int)nums.size();
        vector<vector<bool>> adjacent(n, vector<bool>(n, false));
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                adjacent[i][j] = i != j && (nums[i] % nums[j] == 0 || nums[j] % nums[i] == 0);
            }
        }
        int full = (1 << n) - 1;
        // ways[mask][last]: orderings of the numbers in mask that end with number last.
        vector<vector<long long>> ways(1 << n, vector<long long>(n, 0));
        for (int i = 0; i < n; i++) ways[1 << i][i] = 1;
        for (int mask = 1; mask <= full; mask++) {
            for (int last = 0; last < n; last++) {
                long long count = ways[mask][last];
                if (count == 0) continue;
                for (int nxt = 0; nxt < n; nxt++) {
                    if (adjacent[last][nxt] && !(mask & (1 << nxt))) {
                        long long& cell = ways[mask | (1 << nxt)][nxt];
                        cell = (cell + count) % MOD;
                    }
                }
            }
        }
        long long total = 0;
        for (int last = 0; last < n; last++) total = (total + ways[full][last]) % MOD;
        return (int)total;
    }
};
