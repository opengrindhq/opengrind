#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int splitArray(vector<int>& nums, int k) {
        long long lo = 0, hi = 0;
        for (int x : nums) {
            lo = max(lo, (long long)x);
            hi += x;
        }
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            // Count the parts needed when no part may go above mid.
            int parts = 1;
            long long current = 0;
            for (int x : nums) {
                if (current + x > mid) {
                    parts++;
                    current = x;
                } else {
                    current += x;
                }
            }
            if (parts <= k) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return (int)lo;
    }
};
