#include <vector>
using namespace std;

class Solution {
public:
    int numWays(int steps, int arrLen) {
        const long long MOD = 1000000007LL;
        vector<long long> ways(arrLen, 0);
        ways[0] = 1;
        for (int left = steps - 1; left >= 0; left--) {  // the steps still to make after this one
            vector<long long> before = ways;
            ways.assign(arrLen, 0);
            for (int pos = 0; pos < arrLen; pos++) {
                long long count = before[pos];
                if (count == 0) continue;
                ways[pos] = (ways[pos] + count) % MOD;
                if (pos > 0) ways[pos - 1] = (ways[pos - 1] + count) % MOD;
                if (pos + 1 < arrLen) ways[pos + 1] = (ways[pos + 1] + count) % MOD;
            }
        }
        long long answer = ways[0];
        return (int)answer;
    }
};
