#include <vector>
using namespace std;

class Solution {
public:
    int countNonCrossingMatchings(int n) {
        const long long MOD = 1000000007LL;
        int m = n / 2;
        vector<long long> ways(m + 1, 0);
        ways[0] = 1;
        for (int pairs = 1; pairs <= m; pairs++) {
            long long total = 0;
            for (int k = 0; k < pairs; k++) {
                total = (total + ways[k] * ways[pairs - 1 - k]) % MOD;
            }
            ways[pairs] = total;
        }
        return (int)ways[m];
    }
};
