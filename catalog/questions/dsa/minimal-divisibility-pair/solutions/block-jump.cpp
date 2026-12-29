#include <algorithm>
using namespace std;

class Solution {
public:
    int minDivisibleSum(int a, int b) {
        long long top = max(a, b);
        long long best = -1;
        long long newA = a;
        while (newA <= top) {
            long long copies = (b - 1) / newA + 1;
            // the last new a that still needs this many copies
            long long last = copies == 1 ? top : min(top, (b - 1) / (copies - 1));
            long long reach = copies * newA;
            long long x = newA - a;
            long long y = reach - b;
            long long total = x + y;
            if (best < 0 || total < best) best = total;
            newA = last + 1;
        }
        return (int)best;
    }
};
