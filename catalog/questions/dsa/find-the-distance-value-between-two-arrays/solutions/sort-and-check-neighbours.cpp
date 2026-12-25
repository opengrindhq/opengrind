#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findTheDistanceValue(vector<int>& arr1, vector<int>& arr2, int d) {
        vector<int> ordered = arr2;
        sort(ordered.begin(), ordered.end());
        int count = 0;
        for (int x : arr1) {
            // The first entry at or above x. pos is the length when there is none.
            int pos = lower_bound(ordered.begin(), ordered.end(), x) - ordered.begin();
            bool clear = true;
            // Only the entry on each side of x can be the nearest one.
            if (pos < (int)ordered.size()) {
                int gapAbove = ordered[pos] - x;
                if (gapAbove <= d) clear = false;
            }
            if (pos > 0) {
                int gapBelow = x - ordered[pos - 1];
                if (gapBelow <= d) clear = false;
            }
            if (clear) count++;
        }
        return count;
    }
};
