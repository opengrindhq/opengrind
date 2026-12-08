#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSum(vector<int>& nums1, vector<int>& nums2) {
        const long long MOD = 1000000007LL;
        size_t i = 0, j = 0;
        long long a = 0, b = 0;
        while (i < nums1.size() || j < nums2.size()) {
            if (j >= nums2.size() || (i < nums1.size() && nums1[i] < nums2[j])) {
                a += nums1[i++];
            } else if (i >= nums1.size() || nums2[j] < nums1[i]) {
                b += nums2[j++];
            } else {
                long long best = max(a, b) + nums1[i];
                a = best;
                b = best;
                i++;
                j++;
            }
        }
        return (int)(max(a, b) % MOD);
    }
};
