#include <vector>
using namespace std;

class Solution {
    // Can the subarray arr[lo..hi] become strictly increasing by changing only position k?
    bool fits(const vector<int>& arr, int lo, int hi, int k) {
        bool hasPrev = false;
        int prev = 0;
        for (int p = lo; p <= hi; p++) {
            if (p == k) continue;
            if (hasPrev && arr[p] <= prev) return false;
            prev = arr[p];
            hasPrev = true;
        }
        if (lo < k && k < hi) {
            // An integer must fit strictly between the two neighbours.
            int gap = arr[k + 1] - arr[k - 1];
            if (gap < 2) return false;
        }
        return true;
    }

public:
    int longestAfterOneChange(vector<int>& arr) {
        int n = arr.size();
        int best = 1;
        for (int lo = 0; lo < n; lo++) {
            for (int hi = lo; hi < n; hi++) {
                if (hi - lo + 1 <= best) continue;
                for (int k = lo; k <= hi; k++) {
                    if (fits(arr, lo, hi, k)) {
                        best = hi - lo + 1;
                        break;
                    }
                }
            }
        }
        return best;
    }
};
