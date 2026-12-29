#include <numeric>
using namespace std;

class Solution {
public:
    int minimizeSet(int divisor1, int divisor2, int uniqueCnt1, int uniqueCnt2) {
        long long lcm = (long long)divisor1 / gcd(divisor1, divisor2) * divisor2;
        long long needed = (long long)uniqueCnt1 + uniqueCnt2;
        long long lo = 1, hi = 2 * needed;
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            long long first = mid - mid / divisor1;   // numbers up to mid that list 1 can hold
            long long second = mid - mid / divisor2;  // numbers up to mid that list 2 can hold
            long long together = mid - mid / lcm;     // numbers up to mid that at least one list can hold
            if (first >= uniqueCnt1 && second >= uniqueCnt2 && together >= needed) hi = mid;
            else lo = mid + 1;
        }
        return (int)lo;
    }
};
