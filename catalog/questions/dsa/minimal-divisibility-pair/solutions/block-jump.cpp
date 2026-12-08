#include <algorithm>
using namespace std;

class Solution {
public:
    int minDivisibleSum(int a, int b) {
        long long top = max(a, b);
        long long best = -1;
        long long s = a;
        while (s <= top) {
            long long t = (b - 1) / s;
            long long end = (t == 0) ? top : min(top, (long long)(b - 1) / t);
            long long y = (t + 1) * s - b;
            long long total = (s - a) + y;
            if (best < 0 || total < best) best = total;
            s = end + 1;
        }
        return (int)best;
    }
};
