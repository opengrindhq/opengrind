#include <algorithm>
using namespace std;

class Solution {
public:
    int minReachable(int a, int b) {
        if (b <= 0) return a;
        int r = a % b;
        return min(r, b - r);
    }
};
