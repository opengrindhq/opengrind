#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minNumber(vector<int>& nums1, vector<int>& nums2) {
        vector<bool> inFirst(10, false), inSecond(10, false);
        for (int d : nums1) inFirst[d] = true;
        for (int d : nums2) inSecond[d] = true;
        for (int d = 1; d <= 9; d++)
            if (inFirst[d] && inSecond[d]) return d;
        int a = *min_element(nums1.begin(), nums1.end());
        int b = *min_element(nums2.begin(), nums2.end());
        return min(a, b) * 10 + max(a, b);
    }
};
