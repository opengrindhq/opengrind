#include <utility>
using namespace std;

class Solution {
public:
    int fibRangeSum(int n, int m) {
        const long long MOD = 1000000007LL;
        auto fibPair = [&](long long k) {
            long long a = 0, b = 1;
            long long position = 0;  // a is fib(position), b is fib(position+1)
            for (int i = 31; i >= 0; --i) {
                long long c = a * ((2 * b - a + MOD) % MOD) % MOD;
                long long d = (a * a + b * b) % MOD;
                if ((k >> i) & 1) {
                    a = d;
                    b = (c + d) % MOD;
                } else {
                    a = c;
                    b = d;
                }
                position = 2 * position + ((k >> i) & 1);
            }
            return make_pair(a, b);
        };
        long long fibM2 = fibPair((long long)m + 1).second;
        long long fibN1 = fibPair(n).second;
        long long answer = ((fibM2 - fibN1) % MOD + MOD) % MOD;
        return (int)answer;
    }
};
