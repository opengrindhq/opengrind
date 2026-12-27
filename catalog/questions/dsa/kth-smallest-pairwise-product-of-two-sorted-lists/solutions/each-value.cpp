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
        // The smallest product always comes from two numbers at the ends of their lists.
        long long first = nums1.front(), last = nums1.back();
        long long value = min({first * nums2.front(), first * nums2.back(), last * nums2.front(), last * nums2.back()});
        while (true) {
            long long atMost = 0;
            for (int x : nums1) {
                if (x > 0) {
                    // x * y <= value exactly when y <= value / x, rounded down
                    atMost += upper_bound(nums2.begin(), nums2.end(), floorDiv(value, x)) - nums2.begin();
                } else if (x < 0) {
                    // x * y <= value exactly when y >= value / x, rounded up
                    long long limit = -floorDiv(-value, x);
                    atMost += m - (lower_bound(nums2.begin(), nums2.end(), limit) - nums2.begin());
                } else if (value >= 0) {
                    atMost += m;
                }
            }
            if (atMost >= k) return value;
            value++;
        }
    }
};
