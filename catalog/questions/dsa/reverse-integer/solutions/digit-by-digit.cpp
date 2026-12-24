#include <climits>
using namespace std;

class Solution {
public:
    int reverse(int x) {
        long long rest = x < 0 ? -(long long)x : (long long)x;
        long long flipped = 0;
        while (rest > 0) {
            long long digit = rest % 10;
            flipped = flipped * 10 + digit;
            rest /= 10;
        }
        long long result = x < 0 ? -flipped : flipped;
        if (result < INT_MIN || result > INT_MAX) {
            return 0;
        }
        return (int)result;
    }
};
