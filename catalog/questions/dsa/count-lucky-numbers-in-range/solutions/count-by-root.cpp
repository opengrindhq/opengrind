#include <cmath>
using namespace std;

class Solution {
public:
    long long countLuckyNumbers(long long l, long long r) {
        return upTo(r) - upTo(l - 1);
    }

private:
    static long long upTo(long long n) {
        if (n <= 0) return 0;
        long long s = (long long)sqrtl((long double)n);
        while (s * s > n) s--;
        while ((s + 1) * (s + 1) <= n) s++;
        long long total = 3 * (s - 1);
        long long candidates[3] = {s * s, s * s + s, s * s + 2 * s};
        for (long long x : candidates) {
            if (x <= n) total++;
        }
        return total;
    }
};
