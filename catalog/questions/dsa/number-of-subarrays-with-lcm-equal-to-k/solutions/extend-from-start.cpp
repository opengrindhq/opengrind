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
            for (int j = start; j < n; j++) {
                value = value / gcd(value, (long long)nums[j]) * nums[j];
                // Longer subarrays from this start have a least common multiple that is a multiple of value.
                if (k % value != 0) break;
                if (value == k) count++;
            }
        }
        return count;
    }
};
