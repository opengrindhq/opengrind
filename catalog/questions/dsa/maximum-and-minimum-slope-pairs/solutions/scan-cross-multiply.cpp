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
            // Stretch both slopes to one shared run: the rise of pair i there, then the rise of the largest so far.
            long long hiNew = dy * hiDx, hiOld = hiDy * dx;
            if (hiNew > hiOld) {
                hi = i;
                hiDy = dy;
                hiDx = dx;
            }
            // The same against the smallest so far. A strict test keeps the first pair on a tie.
            long long loNew = dy * loDx, loOld = loDy * dx;
            if (loNew < loOld) {
                lo = i;
                loDy = dy;
                loDx = dx;
            }
        }
        return {hi, lo};
    }
};
