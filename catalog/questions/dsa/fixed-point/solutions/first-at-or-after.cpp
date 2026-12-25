#include <vector>
using namespace std;

class Solution {
public:
    int fixedPoint(vector<int>& arr) {
        int lo = 0, hi = (int)arr.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int value = arr[mid];
            // The gap never falls from left to right, so its sign says which side to drop.
            int gap = value - mid;
            if (gap >= 0) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        // lo is the first position whose gap isn't negative, if there is one. It matches only if the gap is 0.
        return (lo < (int)arr.size() && arr[lo] == lo) ? lo : -1;
    }
};
