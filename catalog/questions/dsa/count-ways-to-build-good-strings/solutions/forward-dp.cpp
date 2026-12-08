#include <vector>
using namespace std;

class Solution {
public:
    int countGoodStrings(int low, int high, int zero, int one) {
        const long long MOD = 1000000007LL;
        vector<long long> ways(high + 1, 0);
        ways[0] = 1;
        for (int length = 1; length <= high; length++) {
            if (length >= zero) ways[length] += ways[length - zero];
            if (length >= one) ways[length] += ways[length - one];
            ways[length] %= MOD;
        }
        long long total = 0;
        for (int length = low; length <= high; length++) {
            total = (total + ways[length]) % MOD;
        }
        return (int)total;
    }
};
