#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSum(vector<int>& nums1, vector<int>& nums2) {
        const long long MOD = 1000000007LL;
        size_t i = 0, j = 0;
        long long a = 0, b = 0;  // the best total of a path now on nums1, and on nums2
        while (i < nums1.size() || j < nums2.size()) {
            if (j >= nums2.size() || (i < nums1.size() && nums1[i] < nums2[j])) {
                int value = nums1[i];
                a += value;
                i++;
            } else if (i >= nums1.size() || nums2[j] < nums1[i]) {
                int value = nums2[j];
                b += value;
                j++;
            } else {
                int value = nums1[i];
                long long kept = max(a, b);  // either list can be reached from here, so only the larger total matters
                a = kept + value;
                b = kept + value;
                i++;
                j++;
            }
        }
        return (int)(max(a, b) % MOD);
    }
};
