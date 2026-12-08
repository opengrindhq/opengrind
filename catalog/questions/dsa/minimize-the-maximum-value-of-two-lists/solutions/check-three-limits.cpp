#include <numeric>
using namespace std;

class Solution {
public:
    int minimizeSet(int divisor1, int divisor2, int uniqueCnt1, int uniqueCnt2) {
        long long d1 = divisor1, d2 = divisor2;
        long long c1 = uniqueCnt1, c2 = uniqueCnt2;
        long long lcm = d1 / gcd(d1, d2) * d2;
        auto feasible = [&](long long limit) {
            return limit - limit / d1 >= c1 && limit - limit / d2 >= c2 && limit - limit / lcm >= c1 + c2;
        };
        long long lo = 1, hi = 2 * (c1 + c2);
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            if (feasible(mid)) hi = mid;
            else lo = mid + 1;
        }
        return (int)lo;
    }
};
