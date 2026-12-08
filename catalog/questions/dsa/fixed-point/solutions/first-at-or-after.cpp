#include <vector>
using namespace std;

class Solution {
public:
    int fixedPoint(vector<int>& arr) {
        int lo = 0, hi = (int)arr.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            // Value minus position never decreases, so the first non-negative gap is the only place a match can start.
            if (arr[mid] >= mid) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return (lo < (int)arr.size() && arr[lo] == lo) ? lo : -1;
    }
};
