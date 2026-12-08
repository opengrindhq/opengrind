#include <string>
using namespace std;

class Solution {
public:
    int numberOfWays(string s, string t, long long k) {
        const long long MOD = 1000000007LL;
        long long n = (long long)s.size();
        string doubled = s + s;
        if (doubled.find(t) == string::npos) {
            return 0;
        }
        long long period = (long long)doubled.find(s, 1);
        long long copies = n / period;
        long long same = (s == t) ? 1 : 0;
        long long sign = (k % 2 == 1) ? -1 : 1;
        long long power = modPow(n - 1, k, MOD);
        long long inverse = modPow(n, MOD - 2, MOD);
        long long back = (((power + (n - 1) * sign) % MOD + MOD) % MOD) * inverse % MOD;
        long long other = (((power - sign) % MOD + MOD) % MOD) * inverse % MOD;
        return (int)((same * back + (copies - same) * other) % MOD);
    }

private:
    static long long modPow(long long base, long long exp, long long mod) {
        long long result = 1;
        base %= mod;
        while (exp > 0) {
            if (exp & 1) {
                result = result * base % mod;
            }
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
};
