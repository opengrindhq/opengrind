#include <algorithm>
using namespace std;

class Solution {
public:
    int topDigit(int x) {
        int best = 0;
        while (x > 0) {
            int digit = x % 10;
            best = max(best, digit);
            x /= 10;
        }
        return best;
    }

    int concatenateLargestDigits(int a, int b, int c) {
        int first = topDigit(a);
        int second = topDigit(b);
        int third = topDigit(c);
        return first * 100 + second * 10 + third;
    }
};
