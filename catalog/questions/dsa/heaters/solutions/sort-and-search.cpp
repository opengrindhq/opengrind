#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int findRadius(vector<int>& houses, vector<int>& heaters) {
        vector<int> ordered = heaters;
        sort(ordered.begin(), ordered.end());
        int m = ordered.size();
        int radius = 0;
        for (int house : houses) {
            // Find the first heater at or past this house. lo ends at m when there is none.
            int lo = 0, hi = m;
            while (lo < hi) {
                int mid = lo + (hi - lo) / 2;
                if (ordered[mid] >= house) hi = mid;
                else lo = mid + 1;
            }
            // A side with no heater counts as endlessly far away.
            int leftGap = lo > 0 ? house - ordered[lo - 1] : INT_MAX;
            int rightGap = lo < m ? ordered[lo] - house : INT_MAX;
            int nearest = min(leftGap, rightGap);
            radius = max(radius, nearest);
        }
        return radius;
    }
};
