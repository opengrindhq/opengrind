#include <climits>
using namespace std;

class Solution {
public:
    bool multiplyOverflows(int a, int b) {
        if (a == 0 || b == 0) return false;
        if (a == -1) return b == INT_MIN;
        if (b == -1) return a == INT_MIN;
        int limit;
        bool outside;
        if (a > 0 && b > 0) {
            limit = INT_MAX / b;
            outside = a > limit;
        } else if (a < 0 && b < 0) {
            limit = INT_MAX / b;
            outside = a < limit;
        } else if (a > 0) {
            limit = INT_MIN / b;
            outside = a > limit;
        } else {
            limit = INT_MIN / a;
            outside = b > limit;
        }
        return outside;
    }
};
