#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minNumber(vector<int>& nums1, vector<int>& nums2) {
        vector<bool> inFirst(10, false), inSecond(10, false);
        for (int d : nums1) inFirst[d] = true;
        for (int d : nums2) inSecond[d] = true;
        for (int digit = 1; digit <= 9; digit++) {
            if (inFirst[digit] && inSecond[digit]) return digit;  // one digit beats any two-digit number
        }
        int smallest1 = *min_element(nums1.begin(), nums1.end());
        int smallest2 = *min_element(nums2.begin(), nums2.end());
        int tens = min(smallest1, smallest2);
        int ones = max(smallest1, smallest2);
        return tens * 10 + ones;
    }
};
