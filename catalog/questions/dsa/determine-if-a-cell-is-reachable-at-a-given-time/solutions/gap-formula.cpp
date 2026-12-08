#include <algorithm>
#include <cstdlib>
using namespace std;

class Solution {
public:
    bool isReachableAtTime(int sx, int sy, int fx, int fy, int t) {
        int dx = abs(fx - sx);
        int dy = abs(fy - sy);
        if (dx == 0 && dy == 0) return t != 1;
        return t >= max(dx, dy);
    }
};
