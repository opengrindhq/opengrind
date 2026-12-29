#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubarraysWithLcm(vector<int>& nums, int k) {
        int n = (int)nums.size();
        int count = 0;
        for (int start = 0; start < n; start++) {
            long long value = 1;
            for (int end = start; end < n; end++) {
                value = value / gcd(value, (long long)nums[end]) * nums[end];  // the LCM of nums[start..end]
                long long remainder = k % value;
                // Every longer subarray from this start has an LCM that is a multiple of value.
                if (remainder != 0) break;
                if (value == k) count++;
            }
        }
        return count;
    }
};
