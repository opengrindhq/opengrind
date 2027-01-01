#include <vector>
using namespace std;

class Solution {
public:
    long long countNonDecreasingSubarrays(vector<int>& nums, int k) {
        int n = nums.size();
        long long total = 0;
        for (int left = 0; left < n; left++) {
            int highest = nums[left];
            long long cost = 0;
            for (int right = left; right < n; right++) {
                if (nums[right] > highest) highest = nums[right];
                int lift = highest - nums[right];  // nums[right] must reach the highest value so far
                cost += lift;
                if (cost > k) break;  // a longer subarray costs at least as much
                total++;
            }
        }
        return total;
    }
};
