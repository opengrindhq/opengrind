#include <vector>
using namespace std;

class Solution {
public:
    vector<int> slopeExtremes(vector<vector<int>>& points) {
        // Rise and run of pair i, with the run always positive.
        auto pairOf = [&](int i, long long& dy, long long& dx) {
            dx = (long long)points[i + 1][0] - points[i][0];
            dy = (long long)points[i + 1][1] - points[i][1];
            if (dx < 0) {
                dx = -dx;
                dy = -dy;
            }
        };
        int hi = 0, lo = 0;
        long long hiDy, hiDx, loDy, loDx, dy, dx;
        pairOf(0, hiDy, hiDx);
        loDy = hiDy;
        loDx = hiDx;
        for (int i = 1; i + 1 < (int)points.size(); i++) {
            pairOf(i, dy, dx);
            if (dy * hiDx > hiDy * dx) {
                hi = i;
                hiDy = dy;
                hiDx = dx;
            }
            if (dy * loDx < loDy * dx) {
                lo = i;
                loDy = dy;
                loDx = dx;
            }
        }
        return {hi, lo};
    }
};
