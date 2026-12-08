#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScoreAfterSplice(vector<int>& nums1, vector<int>& nums2) {
        long long total1 = 0, total2 = 0;
        for (size_t i = 0; i < nums1.size(); i++) {
            total1 += nums1[i];
            total2 += nums2[i];
        }
        long long gain1 = 0, gain2 = 0, run1 = 0, run2 = 0;
        for (size_t i = 0; i < nums1.size(); i++) {
            run1 = max(0LL, run1 + nums2[i] - nums1[i]);
            run2 = max(0LL, run2 + nums1[i] - nums2[i]);
            gain1 = max(gain1, run1);
            gain2 = max(gain2, run2);
        }
        return (int)max(total1 + gain1, total2 + gain2);
    }
};
