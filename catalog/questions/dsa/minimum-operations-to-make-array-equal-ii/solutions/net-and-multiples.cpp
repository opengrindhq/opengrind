#include <vector>
using namespace std;

class Solution {
public:
    long long minOperations(vector<int>& nums1, vector<int>& nums2, int k) {
        if (k == 0) {
            for (size_t i = 0; i < nums1.size(); i++) {
                if (nums1[i] != nums2[i]) return -1;
            }
            return 0;
        }
        long long positive = 0, net = 0;
        for (size_t i = 0; i < nums1.size(); i++) {
            long long d = (long long)nums1[i] - nums2[i];
            if (d % k != 0) return -1;
            net += d;
            if (d > 0) positive += d;
        }
        if (net != 0) return -1;
        return positive / k;
    }
};
