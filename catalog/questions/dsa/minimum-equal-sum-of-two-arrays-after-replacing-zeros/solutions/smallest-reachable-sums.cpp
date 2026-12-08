#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minSum(vector<int>& nums1, vector<int>& nums2) {
        long long sum1 = 0, sum2 = 0, zeros1 = 0, zeros2 = 0;
        for (int x : nums1) {
            sum1 += x;
            if (x == 0) zeros1++;
        }
        for (int x : nums2) {
            sum2 += x;
            if (x == 0) zeros2++;
        }
        // The least each list can reach: every blank takes the value 1.
        long long low1 = sum1 + zeros1, low2 = sum2 + zeros2;
        if (zeros1 == 0 && zeros2 == 0) return sum1 == sum2 ? sum1 : -1;
        // A list with no blanks is fixed, so the target is its sum and the other list must be able to reach it.
        if (zeros1 == 0) return sum1 >= low2 ? sum1 : -1;
        if (zeros2 == 0) return sum2 >= low1 ? sum2 : -1;
        return max(low1, low2);
    }
};
