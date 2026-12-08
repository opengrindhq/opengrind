#include <vector>
using namespace std;

class Solution {
public:
    int findKthPositive(vector<int>& arr, int k) {
        int lo = 0, hi = (int)arr.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            // Missing numbers below arr[mid]: its value, minus the positions at or below it.
            if (arr[mid] - (mid + 1) < k) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        // The lo entries before the answer are all listed, so the answer sits k numbers past them.
        return k + lo;
    }
};
