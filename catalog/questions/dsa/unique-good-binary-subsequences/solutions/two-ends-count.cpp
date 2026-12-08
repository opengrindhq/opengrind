#include <string>
using namespace std;

class Solution {
public:
    int countGoodSubsequences(string binary) {
        const long long MOD = 1000000007LL;
        long long ends[2] = {0, 0};
        bool hasZero = false;
        for (char ch : binary) {
            int bit = ch == '1' ? 1 : 0;
            if (bit == 0) hasZero = true;
            long long total = (ends[0] + ends[1]) % MOD;
            ends[bit] = (total + bit) % MOD;
        }
        return (int)((ends[0] + ends[1] + (hasZero ? 1 : 0)) % MOD);
    }
};
