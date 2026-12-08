#include <string>
using namespace std;

class Solution {
public:
    int countReachable(string s, int k) {
        const long long MOD = 1000000007LL;
        long long exponent = (long long)s.size() - k + 1;
        long long result = 1, base = 2;
        while (exponent > 0) {
            if (exponent & 1) result = result * base % MOD;
            base = base * base % MOD;
            exponent >>= 1;
        }
        return (int)result;
    }
};
