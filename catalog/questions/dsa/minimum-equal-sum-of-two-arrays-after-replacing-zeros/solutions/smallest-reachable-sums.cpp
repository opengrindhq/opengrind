#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minSum(vector<int>& nums1, vector<int>& nums2) {
        long long sum1 = 0, zeros1 = 0, sum2 = 0, zeros2 = 0;
        // The least each list can reach, when every blank takes the value 1.
        long long low1 = 0, low2 = 0;
        for (int x : nums1) {
            sum1 += x;
            if (x == 0) zeros1++;
            low1 = sum1 + zeros1;
        }
        for (int y : nums2) {
            sum2 += y;
            if (y == 0) zeros2++;
            low2 = sum2 + zeros2;
        }
        // A list with no blanks is stuck at its sum, so that sum is the only one that can work.
        long long answer;
        if (zeros1 == 0 && zeros2 == 0) answer = sum1 == sum2 ? sum1 : -1;
        else if (zeros1 == 0) answer = sum1 >= low2 ? sum1 : -1;
        else if (zeros2 == 0) answer = sum2 >= low1 ? sum2 : -1;
        else answer = max(low1, low2);
        return answer;
    }
};
