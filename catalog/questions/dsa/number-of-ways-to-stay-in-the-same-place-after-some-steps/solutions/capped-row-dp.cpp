#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numWays(int steps, int arrLen) {
        const long long MOD = 1000000007LL;
        int reach = steps / 2;  // a walk that goes past this cell has no time to come back
        int cells = min(arrLen, reach + 1);
        vector<long long> ways(cells, 0);
        ways[0] = 1;
        for (int left = steps - 1; left >= 0; left--) {  // the steps still to make after this one
            vector<long long> before = ways;
            ways.assign(cells, 0);
            for (int pos = 0; pos < cells; pos++) {
                long long count = before[pos];
                if (count == 0) continue;
                ways[pos] = (ways[pos] + count) % MOD;
                if (pos > 0) ways[pos - 1] = (ways[pos - 1] + count) % MOD;
                if (pos + 1 < cells) ways[pos + 1] = (ways[pos + 1] + count) % MOD;
            }
        }
        long long answer = ways[0];
        return (int)answer;
    }
};
