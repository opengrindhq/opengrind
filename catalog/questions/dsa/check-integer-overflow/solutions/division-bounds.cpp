#include <climits>
using namespace std;

class Solution {
public:
    bool multiplyOverflows(int a, int b) {
        if (a == 0 || b == 0) return false;
        if (a == -1) return b == INT_MIN;
        if (b == -1) return a == INT_MIN;
        if (a > 0 && b > 0) return a > INT_MAX / b;
        if (a < 0 && b < 0) return a < INT_MAX / b;
        if (a > 0) return a > INT_MIN / b;
        return b > INT_MIN / a;
    }
};
