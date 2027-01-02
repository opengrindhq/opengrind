#include <algorithm>
using namespace std;

class Solution {
public:
    int maxAscent(int days, int up, int down) {
        long long best = 0;
        for (int ups = 0; ups <= days; ups++) {
            long long total = (long long)ups * up;
            long long downs = total / down;
            long long rest = total % down;  // metres still above the start
            long long used = ups + downs;
            if (rest == 0 && used <= days) best = max(best, total);
        }
        return (int)best;
    }
};
