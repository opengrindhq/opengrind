#include <vector>
using namespace std;

class Solution {
public:
    int numberOfWays(int startPos, int endPos, int k) {
        const long long MOD = 1000000007LL;
        // Column k is the start, so the columns cover every position k steps can reach.
        int target = k + endPos - startPos;
        if (target < 0 || target > 2 * k) return 0;
        vector<vector<long long>> ways(k + 1, vector<long long>(2 * k + 1, 0));
        ways[0][k] = 1;
        for (int taken = 1; taken <= k; taken++) {
            const vector<long long>& before = ways[taken - 1];
            vector<long long>& now = ways[taken];
            for (int spot = k - taken + 1; spot < k + taken; spot += 2) {
                now[spot - 1] = (now[spot - 1] + before[spot]) % MOD;
                now[spot + 1] = (now[spot + 1] + before[spot]) % MOD;
            }
        }
        return (int)ways[k][target];
    }
};
