#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubarraysWithLcm(vector<int>& nums, int k) {
        int n = (int)nums.size();
        int count = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                long long value = 1;  // start again from nothing for every subarray
                for (int i = start; i <= end; i++) {
                    long long x = nums[i];
                    value = value / gcd(value, x) * x;
                    // An LCM never shrinks, so past k it can't be k. Leave before it overflows.
                    if (value > k) break;
                }
                if (value == k) count++;
            }
        }
        return count;
    }
};
