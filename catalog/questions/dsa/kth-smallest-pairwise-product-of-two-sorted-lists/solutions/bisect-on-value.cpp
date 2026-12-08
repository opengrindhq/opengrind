#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long kthSmallestProduct(vector<int>& nums1, vector<int>& nums2, long long k) {
        long long m = nums2.size();
        // Floor division that also works for negative numbers.
        auto floorDiv = [](long long a, long long b) {
            long long q = a / b;
            if (a % b != 0 && ((a < 0) != (b < 0))) q--;
            return q;
        };
        auto countAtMost = [&](long long v) {
            long long total = 0;
            for (int x : nums1) {
                if (x > 0) {
                    total += upper_bound(nums2.begin(), nums2.end(), floorDiv(v, x)) - nums2.begin();
                } else if (x < 0) {
                    long long t = -floorDiv(-v, x);
                    total += m - (lower_bound(nums2.begin(), nums2.end(), t) - nums2.begin());
                } else if (v >= 0) {
                    total += m;
                }
            }
            return total;
        };
        long long lo = -10000000000LL, hi = 10000000000LL;
        while (lo < hi) {
            long long mid = lo + (hi - lo) / 2;
            if (countAtMost(mid) >= k) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
