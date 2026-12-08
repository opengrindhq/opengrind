#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxNonDecreasingLength(vector<int>& nums1, vector<int>& nums2) {
        int ending1 = 1, ending2 = 1, best = 1;
        for (size_t i = 1; i < nums1.size(); i++) {
            int next1 = 1, next2 = 1;
            if (nums1[i - 1] <= nums1[i]) next1 = max(next1, ending1 + 1);
            if (nums2[i - 1] <= nums1[i]) next1 = max(next1, ending2 + 1);
            if (nums1[i - 1] <= nums2[i]) next2 = max(next2, ending1 + 1);
            if (nums2[i - 1] <= nums2[i]) next2 = max(next2, ending2 + 1);
            ending1 = next1;
            ending2 = next2;
            best = max({best, ending1, ending2});
        }
        return best;
    }
};
