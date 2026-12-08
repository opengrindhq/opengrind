#include <algorithm>
using namespace std;

class Solution {
public:
    int topDigit(int x) {
        int best = 0;
        while (x > 0) {
            best = max(best, x % 10);
            x /= 10;
        }
        return best;
    }

    int concatenateLargestDigits(int a, int b, int c) {
        return topDigit(a) * 100 + topDigit(b) * 10 + topDigit(c);
    }
};
