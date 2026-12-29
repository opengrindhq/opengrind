#include <algorithm>
using namespace std;

class Solution {
public:
    int minDivisibleSum(int a, int b) {
        long long best = -1;
        for (long long newA = a; newA <= max(a, b); newA++) {
            long long copies = (b - 1) / newA + 1;
            long long reach = copies * newA;
            long long x = newA - a;
            long long y = reach - b;
            long long total = x + y;
            if (best < 0 || total < best) best = total;
        }
        return (int)best;
    }
};
